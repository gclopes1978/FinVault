using Gclopes.FinVault.Investments.DTO;

namespace Gclopes.FinVault.Investments.Services.Interfaces;

public interface ITrading212ImportService
{
    Task<int> ImportAsync(
        string userId,
        Trading212StatementImportRequest request,
        CancellationToken cancellationToken = default);
}