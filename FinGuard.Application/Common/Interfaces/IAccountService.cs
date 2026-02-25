using FinGuard.Application.DTOs;

namespace FinGuard.Application.Common.Interfaces
{
    public interface IAccountService
    {
        Task<Guid> CreateAccountAsync(CreateAccountDto request);
        Task<decimal> GetBalanceAsync(Guid accountId);
    }
}