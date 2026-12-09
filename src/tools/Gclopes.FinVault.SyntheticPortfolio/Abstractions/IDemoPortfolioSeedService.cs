using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Abstractions;

public interface IDemoPortfolioSeedService
{
    Task<int> SeedPdfAsync(
        InputDocument document,
        string extractedDataJson,
        CancellationToken cancellationToken);

    Task<int> SeedXtbAsync(
        InputDocument document,
        CancellationToken cancellationToken);
}
