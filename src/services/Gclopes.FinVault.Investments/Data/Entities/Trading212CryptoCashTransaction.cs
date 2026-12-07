namespace Gclopes.FinVault.Investments.Data.Entities;

/// <summary>
/// Represents a cryptocurrency cash transaction extracted from a Trading212 PDF statement.
/// </summary>
public class Trading212CryptoCashTransaction : Trading212StatementRecord
{

    // Cash transaction data extracted from the PDF
    public string? Time { get; set; }
    public string? Type { get; set; }
    public string? Amount { get; set; }
}