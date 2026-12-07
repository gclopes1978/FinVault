using Gclopes.FinVault.Investments.DTO;

namespace Gclopes.FinVault.Investments.Services.Interfaces;

public interface IPortfolioService
{
    Task<List<PortfolioDto>> GetPortfolioAsync(
        string userId,
        CancellationToken cancellationToken = default);
}