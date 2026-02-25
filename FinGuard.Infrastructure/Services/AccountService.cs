using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using FinGuard.Domain.Entities;
using FinGuard.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace FinGuard.Infrastructure.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;

        public AccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> CreateAccountAsync(CreateAccountDto request)
        {
            // 1. Otomatik Hesap Numarası Üret (TR + 10 Hane)
            string autoAccountNumber;
            do
            {
                var random = new Random();
                // Örn: TR4810293847
                autoAccountNumber = "TR" + random.NextInt64(1000000000, 9999999999).ToString();
            }
            while (await _context.Accounts.AnyAsync(a => a.AccountNumber == autoAccountNumber));

            var account = new Account
            {
                UserId = request.UserId,
                AccountNumber = autoAccountNumber, // <-- Otomatik atadık
                AccountType = request.AccountType,
                Currency = request.Currency,
                Balance = request.InitialBalance
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return account.Id;
        }

        public async Task<decimal> GetBalanceAsync(Guid accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            return account?.Balance ?? 0;
        }
    }
}
