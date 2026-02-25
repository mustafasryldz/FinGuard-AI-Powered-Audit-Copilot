using FinGuard.Domain.Enums;

namespace FinGuard.Application.DTOs
{
    public class CreateAccountDto
    {
        public Guid UserId { get; set; }
        //public string AccountNumber { get; set; } //randomlayacağız
        public AccountType AccountType { get; set; }
        public string Currency { get; set; } = "TRY";
        public decimal InitialBalance { get; set; } = 0; // İlk açılış bakiyesi
    }
}
