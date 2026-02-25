using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using FinGuard.Domain.Entities;
using FinGuard.Domain.Enums;
using FinGuard.Persistence.Contexts;

namespace FinGuard.Infrastructure.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task TransferAsync(TransferDto request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fromAccount = await _context.Accounts.FindAsync(request.FromAccountId);
                var toAccount = await _context.Accounts.FindAsync(request.ToAccountId);

                if (fromAccount == null || toAccount == null) throw new Exception("Hesaplardan biri bulunamadı.");
                if (fromAccount.Balance < request.Amount) throw new Exception("Yetersiz bakiye.");

                // 1. Bakiyeleri Güncelle
                fromAccount.Balance -= request.Amount;
                toAccount.Balance += request.Amount;

                // 2. Transfer Kayıtlarını Oluştur (Loglama)
                _context.Transactions.Add(new Transaction
                {
                    AccountId = fromAccount.Id,
                    Amount = -request.Amount,
                    TransactionType = TransactionType.Transfer,
                    Description = $"Giden Transfer: {toAccount.AccountNumber} - {request.Description}"
                });

                _context.Transactions.Add(new Transaction
                {
                    AccountId = toAccount.Id,
                    Amount = request.Amount,
                    TransactionType = TransactionType.Transfer,
                    Description = $"Gelen Transfer: {fromAccount.AccountNumber} - {request.Description}"
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}