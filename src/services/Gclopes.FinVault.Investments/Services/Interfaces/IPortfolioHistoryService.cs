using Gclopes.FinVault.Investments.DTO;

namespace Gclopes.FinVault.Investments.Services.Interfaces;

public interface IPortfolioHistoryService
{
    Task<List<TransactionDto>> GetPortfolioHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default);
}