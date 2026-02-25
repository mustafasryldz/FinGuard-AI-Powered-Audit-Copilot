using FinGuard.Application.Common.Interfaces;
using FinGuard.Domain.Enums;
using FinGuard.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
namespace FinGuard.Infrastructure.Workers
{
    public class TransactionAuditWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TransactionAuditWorker> _logger;

        // BackgroundService'ler Singleton çalışır. Bu yüzden DbContext gibi Scoped servisleri IServiceProvider üzerinden almalıyız.
        public TransactionAuditWorker(IServiceProvider serviceProvider, ILogger<TransactionAuditWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AuditPilot AI Worker başlatıldı. Sistemdeki işlemleri izliyor...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Yeni bir Scope oluştur (DbContext'i güvenle kullanmak için)
                    using var scope = _serviceProvider.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var aiAuditService = scope.ServiceProvider.GetRequiredService<IAiAuditService>();

                    // Sadece "Pending" olan işlemleri çek (Sistemi yormamak için her seferinde en fazla 5 tane alalım)
                    var pendingTransactions = await dbContext.Transactions
                        .Include(t => t.Account)
                        .ThenInclude(a => a.User)
                        .Where(t => t.AuditStatus == AuditStatus.Pending)
                        .Take(5)
                        .ToListAsync(stoppingToken);

                    foreach (var transaction in pendingTransactions)
                    {
                        _logger.LogInformation($"AI analizine başlandı -> İşlem ID: {transaction.Id}");

                        var userFullName = $"{transaction.Account.User.FirstName} {transaction.Account.User.LastName}";

                        // Semantic Kernel'ı tetikle
                        var (riskScore, analysis, isFlagged) = await aiAuditService.AnalyzeTransactionAsync(
                            transaction.Description,
                            transaction.Amount,
                            userFullName);

                        // İşlemi AI sonuçlarıyla güncelle
                        transaction.RiskScore = riskScore;
                        transaction.AiAnalysisDetails = analysis;
                        transaction.AuditStatus = isFlagged ? AuditStatus.Flagged : AuditStatus.Cleared;

                        _logger.LogInformation($"Analiz tamamlandı. Skor: {riskScore} | Durum: {transaction.AuditStatus}");
                    }

                    // Eğer işlem yapıldıysa veritabanına kaydet
                    if (pendingTransactions.Any())
                    {
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Worker hatası: {ex.Message}");
                }

                // Döngü her döndüğünde veritabanını ve API limitlerini yormamak için 10 saniye bekle
                await Task.Delay(30000, stoppingToken);
            }
        }
    }
}
