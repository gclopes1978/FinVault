namespace Gclopes.FinVault.Investments.Data.Entities;

public class Trading212Transaction : Trading212StatementRecord
{
    public Trading212PdfStatement Trading212PdfStatement { get; set; } = null!;

    public string? ExecutionDate { get; set; }
    public string? Instrument { get; set; }
    public string? Isin { get; set; }
    public string? OrderId { get; set; }
    public string? Direction { get; set; }
    public string? Quantity { get; set; }
    public string? ExecutionPrice { get; set; }
    public string? ExecutionValue { get; set; }
    public string? OrderType { get; set; }
    public string? ExecutionVenue { get; set; }
    public string? Session { get; set; }
    public string? ExchangeRate { get; set; }
    public string? ExchangeFee { get; set; }
    public string? ExchangeAndGovernmentTaxes { get; set; }
    public string? ReturnValue { get; set; }
    public string? FinalValue { get; set; }
}