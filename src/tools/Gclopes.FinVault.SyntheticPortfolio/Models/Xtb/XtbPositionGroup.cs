namespace Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

public sealed record XtbPositionGroup(
    string Category,
    string Product,
    string PositionType,
    int Count);