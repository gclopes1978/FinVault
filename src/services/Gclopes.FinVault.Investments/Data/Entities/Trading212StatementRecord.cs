namespace Gclopes.FinVault.Investments.Data.Entities;

public abstract class Trading212StatementRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Trading212PdfStatementId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}