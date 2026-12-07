namespace Gclopes.FinVault.Investments.Data.Entities;

public class Trading212Position : Trading212StatementRecord
{
    // Instrument information
    public string? Instrument { get; set; }
    public string? Isin { get; set; }

    // Position details
    public string? Quantity { get; set; }
    public string? AveragePrice { get; set; }
    public string? CurrentPrice { get; set; }

    // Instrument currency values
    public string? InstrumentCurrencyReturn { get; set; }
    public string? InstrumentCurrencyValue { get; set; }

    // Currency conversion
    public string? ExchangeRate { get; set; }

    // Account currency values
    public string? AccountCurrencyReturn { get; set; }
    public string? AccountCurrencyValue { get; set; }
}