using Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Xtb;

public static class XtbSyntheticProfileMapper
{
    public static XtbSyntheticProfile Map(XtbExtractionResult extractionResult)
    {
        ArgumentNullException.ThrowIfNull(extractionResult);

        return new XtbSyntheticProfile(
            extractionResult.ClosedPositionsCount,
            extractionResult.OpenPositionsCount,
            extractionResult.CashOperationsCount,
            [.. extractionResult.ClosedPositions],
            [.. extractionResult.OpenPositions],
            [.. extractionResult.CashOperations]);
    }
}