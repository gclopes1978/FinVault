namespace Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

public sealed record XtbExtractionResult(
    int ClosedPositionsCount,
    int CashOperationsCount,
    int OpenPositionsCount,
    IReadOnlyList<XtbPositionGroup> ClosedPositions,
    IReadOnlyList<XtbPositionGroup> OpenPositions,
    IReadOnlyList<XtbCashOperationGroup> CashOperations);