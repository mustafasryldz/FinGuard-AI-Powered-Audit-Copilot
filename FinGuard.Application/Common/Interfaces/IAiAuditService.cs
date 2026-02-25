namespace FinGuard.Application.Common.Interfaces
{
    public interface IAiAuditService
    {
        Task<(int RiskScore, string Analysis, bool IsFlagged)> AnalyzeTransactionAsync(string description, decimal amount, string userFullName);
    }
}
