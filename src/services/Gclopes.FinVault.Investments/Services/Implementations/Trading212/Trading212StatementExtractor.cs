using System.Text.Json;
using Gclopes.FinVault.Investments.Data.Entities;

namespace Gclopes.FinVault.Investments.Services.Implementations.Trading212;

public static class Trading212StatementExtractor
{
    private const string QuantityField = "quantity";
    public static Trading212StatementRecords Extract(JsonElement data)
    {
        return new Trading212StatementRecords(
            ExtractRecords(data, "investTransactions", MapTransaction),
            ExtractRecords(data, "investPositions", MapPosition),
            ExtractRecords(data, "investCashTransactions", MapCashTransaction),
            ExtractRecords(data, "dividends", MapDividend),
            ExtractRecords(data, "cryptoTransactions", MapCryptoTransaction),
            ExtractRecords(data, "cryptoPositions", MapCryptoPosition),
            ExtractRecords(data, "cryptoCashTransactions", MapCryptoCashTransaction)
        );
    }

    private static List<T> ExtractRecords<T>(
        JsonElement data,
        string sectionName,
        Func<JsonElement, T> mapRecord)
    {
        var result = new List<T>();

        foreach (var table in data.GetProperty(sectionName).EnumerateArray())
        {
            foreach (var record in table.GetProperty("records").EnumerateArray())
            {
                result.Add(mapRecord(record));
            }
        }

        return result;
    }

    private static Trading212Transaction MapTransaction(JsonElement record)
    {
        return new Trading212Transaction
        {
            ExecutionDate = GetOptionalString(record, "execution_date"),
            Instrument = GetOptionalString(record, "instrument"),
            Isin = GetOptionalString(record, "isin"),
            OrderId = GetOptionalString(record, "order_id"),
            Direction = GetOptionalString(record, "direction"),
            Quantity = GetOptionalString(record, QuantityField),
            ExecutionPrice = GetOptionalString(record, "execution_price"),
            ExecutionValue = GetOptionalString(record, "execution_value"),
            OrderType = GetOptionalString(record, "order_type"),
            ExecutionVenue = GetOptionalString(record, "execution_venue"),
            Session = GetOptionalString(record, "session"),
            ExchangeRate = GetOptionalString(record, "exchange_rate"),
            ExchangeFee = GetOptionalString(record, "exchange_fee"),
            ExchangeAndGovernmentTaxes = GetOptionalString(record, "exchange_and_government_taxes"),
            ReturnValue = GetOptionalString(record, "return_value"),
            FinalValue = GetOptionalString(record, "final_value")
        };
    }

    private static Trading212Position MapPosition(JsonElement record)
    {
        return new Trading212Position
        {
            Instrument = GetOptionalString(record, "instrument"),
            Isin = GetOptionalString(record, "isin"),
            Quantity = GetOptionalString(record, QuantityField),
            AveragePrice = GetOptionalString(record, "average_price"),
            CurrentPrice = GetOptionalString(record, "current_price"),
            InstrumentCurrencyReturn = GetOptionalString(record, "instrument_currency_return"),
            InstrumentCurrencyValue = GetOptionalString(record, "instrument_currency_value"),
            ExchangeRate = GetOptionalString(record, "exchange_rate"),
            AccountCurrencyReturn = GetOptionalString(record, "account_currency_return"),
            AccountCurrencyValue = GetOptionalString(record, "account_currency_value")
        };
    }

    private static Trading212CashTransaction MapCashTransaction(JsonElement record)
    {
        return new Trading212CashTransaction
        {
            Time = GetOptionalString(record, "time"),
            Type = GetOptionalString(record, "type"),
            Amount = GetOptionalString(record, "amount")
        };
    }

    private static Trading212Dividend MapDividend(JsonElement record)
    {
        return new Trading212Dividend
        {
            Instrument = GetOptionalString(record, "instrument"),
            Isin = GetOptionalString(record, "isin"),
            IssuerCountry = GetOptionalString(record, "issuer_country"),
            EligibleAssets = GetOptionalString(record, "eligible_assets"),
            PaymentDate = GetOptionalString(record, "payment_date"),
            AmountPerShare = GetOptionalString(record, "amount_per_share"),
            TotalInstrumentCurrency = GetOptionalString(record, "total_instrument_currency"),
            WithholdingTaxRate = GetOptionalString(record, "withholding_tax_rate"),
            WithholdingTax = GetOptionalString(record, "withholding_tax"),
            ExchangeRate = GetOptionalString(record, "exchange_rate"),
            TotalAccountCurrency = GetOptionalString(record, "total_account_currency")
        };
    }

    private static Trading212CryptoTransaction MapCryptoTransaction(JsonElement record)
    {
        return new Trading212CryptoTransaction
        {
            ExecutionDate = GetOptionalString(record, "execution_date"),
            AssetSymbol = GetOptionalString(record, "asset_symbol"),
            AssetName = GetOptionalString(record, "asset_name"),
            OrderId = GetOptionalString(record, "order_id"),
            ExecutionId = GetOptionalString(record, "execution_id"),
            Direction = GetOptionalString(record, "direction"),
            Quantity = GetOptionalString(record, "quantity"),
            ExecutionPrice = GetOptionalString(record, "execution_price"),
            Value = GetOptionalString(record, "value"),
            RealizedProfitLoss = GetOptionalString(record, "realized_profit_loss")
        };
    }

    private static Trading212CryptoPosition MapCryptoPosition(JsonElement record)
    {
        return new Trading212CryptoPosition
        {
            AssetSymbol = GetOptionalString(record, "asset_symbol"),
            AssetName = GetOptionalString(record, "asset_name"),
            Quantity = GetOptionalString(record, "quantity"),
            OpenPrice = GetOptionalString(record, "open_price"),
            CurrentPrice = GetOptionalString(record, "current_price"),
            UnrealizedProfitLoss = GetOptionalString(record, "unrealized_profit_loss"),
            Value = GetOptionalString(record, "value")
        };
    }

    private static Trading212CryptoCashTransaction MapCryptoCashTransaction(JsonElement record)
    {
        return new Trading212CryptoCashTransaction
        {
            Time = GetOptionalString(record, "time"),
            Type = GetOptionalString(record, "type"),
            Amount = GetOptionalString(record, "amount")
        };
    }

    private static string? GetOptionalString(JsonElement record, string propertyName)
    {
        if (!record.TryGetProperty(propertyName, out var property) ||
            property.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        return property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : property.ToString();
    }
}

public sealed record Trading212StatementRecords(
    List<Trading212Transaction> Transactions,
    List<Trading212Position> Positions,
    List<Trading212CashTransaction> CashTransactions,
    List<Trading212Dividend> Dividends,
    List<Trading212CryptoTransaction> CryptoTransactions,
    List<Trading212CryptoPosition> CryptoPositions,
    List<Trading212CryptoCashTransaction> CryptoCashTransactions);