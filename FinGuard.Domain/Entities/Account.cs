using FinGuard.Domain.Common;
using FinGuard.Domain.Enums;
using System.Transactions;

namespace FinGuard.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; } // Para için DAİMA decimal kullanılır.
        public string Currency { get; set; } = "TRY";
        public AccountType AccountType { get; set; }

        // Foreign Key
        public Guid UserId { get; set; }

        // İlişkiler
        public User User { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
