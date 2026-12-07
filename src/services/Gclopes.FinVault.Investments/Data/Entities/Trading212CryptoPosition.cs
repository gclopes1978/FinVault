namespace Gclopes.FinVault.Investments.Data.Entities;

/// <summary>
/// Represents a cryptocurrency position extracted from a Trading212 PDF statement.
/// </summary>
public class Trading212CryptoPosition : Trading212StatementRecord
{

    // Cryptocurrency position data extracted from the PDF
    public string? AssetSymbol { get; set; }
    public string? AssetName { get; set; }
    public string? Quantity { get; set; }
    public string? OpenPrice { get; set; }
    public string? CurrentPrice { get; set; }
    public string? UnrealizedProfitLoss { get; set; }
    public string? Value { get; set; }

}