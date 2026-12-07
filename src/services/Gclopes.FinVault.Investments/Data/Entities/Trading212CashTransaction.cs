namespace Gclopes.FinVault.Investments.Data.Entities;

public class Trading212CashTransaction : Trading212StatementRecord
{

    // Cash transaction details
    public string? Time { get; set; }
    public string? Type { get; set; }
    public string? Amount { get; set; }
}