using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Abstractions;

public interface IInputDocumentDiscoveryService
{
    Task<IReadOnlyList<InputDocument>> DiscoverAsync(
        CancellationToken cancellationToken = default);
}