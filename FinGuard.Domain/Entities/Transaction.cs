using FinGuard.Domain.Common;
using FinGuard.Domain.Enums;

namespace FinGuard.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public TransactionType TransactionType { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        // Hangi hesaptan işlem yapıldı?
        public Guid AccountId { get; set; }
        public Account Account { get; set; }


        // İşlemin denetim durumu (Varsayılan olarak hepsi Pending başlar)
        public AuditStatus AuditStatus { get; set; } = AuditStatus.Pending;

        // Yapay Zekanın vereceği Risk Skoru (0-100 arası)
        public int RiskScore { get; set; } = 0;

        // Yapay Zekanın kararına dair detaylı açıklama (Neden şüpheli buldu?)
        public string? AiAnalysisDetails { get; set; }
    }
}
