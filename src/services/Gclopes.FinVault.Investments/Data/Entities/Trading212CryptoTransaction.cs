namespace Gclopes.FinVault.Investments.Data.Entities;

/// <summary>
/// Represents an executed cryptocurrency transaction extracted from a Trading212 PDF statement.
/// </summary>
public class Trading212CryptoTransaction : Trading212StatementRecord
{
    
    // Transaction data extracted from the PDF
    public string? ExecutionDate { get; set; }
    public string? AssetSymbol { get; set; }
    public string? AssetName { get; set; }
    public string? OrderId { get; set; }
    public string? ExecutionId { get; set; }
    public string? Direction { get; set; }
    public string? Quantity { get; set; }
    public string? ExecutionPrice { get; set; }
    public string? Value { get; set; }
    public string? RealizedProfitLoss { get; set; }
}