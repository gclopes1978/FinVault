namespace Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

public sealed record XtbCashOperationGroup(
    string OperationType,
    string Category,
    string Product,
    int Count);