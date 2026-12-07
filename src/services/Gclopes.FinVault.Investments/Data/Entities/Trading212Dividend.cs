namespace Gclopes.FinVault.Investments.Data.Entities;

public class Trading212Dividend : Trading212StatementRecord
{

    // Instrument information
    public string? Instrument { get; set; }
    public string? Isin { get; set; }
    public string? IssuerCountry { get; set; }

    // Dividend details
    public string? EligibleAssets { get; set; }
    public string? PaymentDate { get; set; }
    public string? AmountPerShare { get; set; }

    // Instrument currency values
    public string? TotalInstrumentCurrency { get; set; }

    // Tax information
    public string? WithholdingTaxRate { get; set; }
    public string? WithholdingTax { get; set; }

    // Currency conversion
    public string? ExchangeRate { get; set; }

    // Account currency value
    public string? TotalAccountCurrency { get; set; }
}