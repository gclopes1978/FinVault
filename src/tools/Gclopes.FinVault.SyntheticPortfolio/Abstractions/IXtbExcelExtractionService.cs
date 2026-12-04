using Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

namespace Gclopes.FinVault.SyntheticPortfolio.Abstractions;

public interface IXtbExcelExtractionService
{
    Task<XtbExtractionResult> ExtractAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}