using FinGuard.Application.DTOs;

namespace FinGuard.Application.Common.Interfaces
{
    public interface ITransactionService
    {
        Task TransferAsync(TransferDto request);
    }
}
