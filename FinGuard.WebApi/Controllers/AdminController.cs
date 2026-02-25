using FinGuard.Persistence.Contexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinGuard.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly FinGuard.Infrastructure.Services.AiSettingsManager _aiSettings;
        public AdminController(ApplicationDbContext context, FinGuard.Infrastructure.Services.AiSettingsManager aiSettings)
        {
            _context = context;
            _aiSettings = aiSettings;
        }

        // 1. Dashboard Özet İstatistikleri (KPI)
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalAccounts = await _context.Accounts.CountAsync();

            // Bankadaki toplam para (Likidite)
            var totalLiquidity = await _context.Accounts.SumAsync(a => a.Balance);

            // Son 24 saatteki işlem hacmi (Timestamp yerine CreatedAt kullanıyoruz)
            var todayTransactions = await _context.Transactions
                .Where(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-1))
                .CountAsync();

            return Ok(new
            {
                TotalUsers = totalUsers,
                TotalAccounts = totalAccounts,
                TotalLiquidity = totalLiquidity,
                DailyTransactionCount = todayTransactions
            });
        }

        // 2. Tüm İşlemleri Listele (Audit Log Gibi)
        [HttpGet("all-transactions")]
        public async Task<IActionResult> GetAllTransactions()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.User)
                .OrderByDescending(t => t.CreatedAt) // BURASI DÜZELDİ
                .Take(50)
                .Select(t => new
                {
                    t.Id,
                    AccountId = t.AccountId, //  Frontend hesabı dondurabilsin diye gönderiyoruz!
                    Date = t.CreatedAt, // BURASI DÜZELDİ
                    Amount = t.Amount,
                    Description = t.Description,
                    AccountNumber = t.Account.AccountNumber,
                    UserFullName = $"{t.Account.User.FirstName} {t.Account.User.LastName}",
                    Type = t.TransactionType.ToString(),

                    // --- YENİ EKLENEN AI DENETİM ALANLARI ---
                    AuditStatus = t.AuditStatus.ToString(), // Enum'ı metne çeviriyoruz (Pending, Cleared, Flagged)
                    RiskScore = t.RiskScore,
                    AiAnalysisDetails = t.AiAnalysisDetails
                })
                .ToListAsync();

            return Ok(transactions);
        }
        // 3. İşlemi Temize Çıkar (False Positive)
        [HttpPost("transactions/{id}/clear")]
        public async Task<IActionResult> ClearTransaction(Guid id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound("İşlem bulunamadı.");

            transaction.AuditStatus = Domain.Enums.AuditStatus.Cleared;
            transaction.AiAnalysisDetails += " | [PERSONEL ONAYI: Güvenli olarak işaretlendi.]";

            await _context.SaveChangesAsync();
            return Ok(new { message = "İşlem başarıyla temize çıkarıldı." });
        }

        // 4. İşlemi İptal Et (Parayı İade Et)
        [HttpPost("transactions/{id}/cancel")]
        public async Task<IActionResult> CancelTransaction(Guid id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null) return NotFound("İşlem bulunamadı.");
            if (transaction.AuditStatus == Domain.Enums.AuditStatus.Rejected) return BadRequest("İşlem zaten iptal edilmiş.");

            // Parayı iade etme mantığı (Eğer giden paraysa hesaba geri ekle)
            if (transaction.Amount < 0)
            {
                transaction.Account.Balance += Math.Abs(transaction.Amount);
            }
            else
            {
                // Gelen paraysa hesaptan düş (Karşı tarafa iade gibi düşünelim)
                transaction.Account.Balance -= transaction.Amount;
            }

            transaction.AuditStatus = Domain.Enums.AuditStatus.Rejected;
            transaction.AiAnalysisDetails += " | [PERSONEL İPTALİ: İşlem reddedildi ve tutar iade edildi.]";

            await _context.SaveChangesAsync();
            return Ok(new { message = "İşlem iptal edildi ve bakiye geri yüklendi." });
        }

        // 5. Hesabı Dondur (Bloke Et)
        [HttpPost("accounts/{accountId}/freeze")]
        public async Task<IActionResult> FreezeAccount(Guid accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return NotFound("Hesap bulunamadı.");

            // Not: İleride Account entity'sine "IsActive" veya "IsFrozen" kolonu ekleyebiliriz.
            // Şimdilik sadece bakiyeyi sıfırlayarak veya bir not düşerek simüle edelim.
            // Gerçek bir senaryoda account.IsFrozen = true; yapılır.

            return Ok(new { message = "Hesap başarıyla donduruldu (Simülasyon)." });
        }
        // 6. Detaylı İnceleme Başlat (L2 Escalation)
        [HttpPost("transactions/{id}/investigate")]
        public async Task<IActionResult> InvestigateTransaction(Guid id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound("İşlem bulunamadı.");

            transaction.AuditStatus = Domain.Enums.AuditStatus.Investigating;
            transaction.AiAnalysisDetails += " | [L2 İNCELEMESİ: Vaka ekibine aktarıldı, detaylı soruşturma sürüyor.]";

            await _context.SaveChangesAsync();
            return Ok(new { message = "İşlem detaylı incelemeye (L2) alındı." });
        }

        // 7. Mevcut AI Sağlayıcısını Getir
        [HttpGet("ai-provider")]
        public IActionResult GetAiProvider()
        {
            return Ok(new { useLocalAi = _aiSettings.UseLocalAi });
        }

        // 8. AI Sağlayıcısını Değiştir (Cloud <-> Local)
        [HttpPost("ai-provider")]
        public IActionResult SetAiProvider([FromBody] AiProviderDto dto)
        {
            _aiSettings.UseLocalAi = dto.UseLocalAi;
            return Ok(new { message = "AI Modeli Güncellendi." });
        }

        public class AiProviderDto { public bool UseLocalAi { get; set; } }
    }
}