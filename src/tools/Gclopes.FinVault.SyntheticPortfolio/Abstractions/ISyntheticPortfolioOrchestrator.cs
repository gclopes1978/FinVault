namespace Gclopes.FinVault.SyntheticPortfolio.Abstractions;

public interface ISyntheticPortfolioOrchestrator
{
    Task ExecuteAsync(CancellationToken cancellationToken);
}