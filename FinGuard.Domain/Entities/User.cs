using FinGuard.Domain.Common;

namespace FinGuard.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // Şifreyi asla düz metin saklamayız!
        public string CustomerNumber { get; set; } // Müşteri No

        // İlişkiler (Navigation Properties)
        public ICollection<Account> Accounts { get; set; }
    }
}
