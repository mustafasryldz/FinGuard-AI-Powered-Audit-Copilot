using FinGuard.Application.DTOs;
using FluentValidation;

namespace FinGuard.Application.Validators
{
    public class TransferDtoValidator : AbstractValidator<TransferDto>
    {
        public TransferDtoValidator()
        {
            // Paranın eksi veya sıfır olmasını engelle
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Transfer tutarı 0'dan büyük olmalıdır.");

            // Gönderen ve Alan hesap aynı olamaz
            RuleFor(x => x.ToAccountId)
                .NotEqual(x => x.FromAccountId).WithMessage("Kendi hesabınıza transfer yapamazsınız.");

            // Açıklama boş olamaz ve çok uzun olamaz
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Transfer açıklaması zorunludur.")
                .MaximumLength(100).WithMessage("Açıklama 100 karakterden uzun olamaz.");
        }
    }
}