namespace Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

public sealed record XtbSyntheticProfile(
    int TotalClosedPositions,
    int TotalOpenPositions,
    int TotalCashOperations,
    IReadOnlyList<XtbPositionGroup> ClosedPositions,
    IReadOnlyList<XtbPositionGroup> OpenPositions,
    IReadOnlyList<XtbCashOperationGroup> CashOperations);