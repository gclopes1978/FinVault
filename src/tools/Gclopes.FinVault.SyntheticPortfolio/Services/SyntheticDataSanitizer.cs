using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

public static class SyntheticDataSanitizer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly string[] Trading212Sections =
    [
        "investTransactions",
        "investPositions",
        "investCashTransactions",
        "dividends",
        "cryptoTransactions",
        "cryptoPositions",
        "cryptoCashTransactions"
    ];

    public static SyntheticBankStatement SanitizeBankStatement(
        string dataJson,
        string seed)
    {
        var source = JsonSerializer.Deserialize<BankStatementData>(dataJson, JsonOptions)
            ?? throw new InvalidDataException("The bank statement data is empty.");
        var values = new DeterministicSyntheticValueGenerator(seed);
        var initialBalance = values.NextDecimal(500m, 5000m);
        var balance = initialBalance;
        var transactions = new List<SyntheticBankTransaction>();

        foreach (var (transaction, index) in source.Transactions.Select((item, index) => (item, index)))
        {
            var type = transaction.Type?.Trim().ToUpperInvariant();
            if (type is not ("C" or "D"))
            {
                throw new InvalidDataException(
                    "A bank transaction has an unsupported movement type.");
            }

            var amount = values.NextDecimal(5m, 1500m);
            balance = type == "C" ? balance + amount : balance - amount;

            transactions.Add(new SyntheticBankTransaction(
                RequireDate(transaction.Date, "dd-MM-yyyy"),
                RequireDate(transaction.ValueDate, "dd-MM-yyyy"),
                $"Demo transaction {index + 1:D3}",
                amount,
                type,
                balance));
        }

        return new SyntheticBankStatement(initialBalance, balance, transactions);
    }

    public static SyntheticPensionFundMovement SanitizePensionFund(
        string dataJson,
        string seed)
    {
        var source = JsonSerializer.Deserialize<PensionFundData>(dataJson, JsonOptions)
            ?? throw new InvalidDataException("The pension fund data is empty.");
        var values = new DeterministicSyntheticValueGenerator(seed);
        var quantity = values.NextDecimal(0.1m, 500m, 4);
        var unitPrice = values.NextDecimal(1m, 100m, 4);

        return new SyntheticPensionFundMovement(
            RequireDate(source.Date, "yyyy-MM-dd"),
            quantity,
            unitPrice,
            decimal.Round(quantity * unitPrice, 2));
    }

    public static IReadOnlyList<SyntheticPensionInsuranceMovement> SanitizePensionInsurance(
        string dataJson,
        string seed)
    {
        var source = JsonSerializer.Deserialize<List<PensionInsuranceData>>(dataJson, JsonOptions)
            ?? throw new InvalidDataException("The pension insurance data is empty.");
        var values = new DeterministicSyntheticValueGenerator(seed);
        var balance = values.NextDecimal(1000m, 10000m);
        var movements = new List<SyntheticPensionInsuranceMovement>(source.Count);

        foreach (var (movement, index) in source.Select((item, index) => (item, index)))
        {
            var debit = movement.Debit is > 0m
                ? values.NextDecimal(10m, 1000m)
                : 0m;
            var credit = movement.Credit is > 0m
                ? values.NextDecimal(10m, 1500m)
                : 0m;
            balance = balance + credit - debit;

            movements.Add(new SyntheticPensionInsuranceMovement(
                $"Demo movement {index + 1:D3}",
                movement.Receipt is null ? null : $"DEMO-{index + 1:D6}",
                RequireDate(movement.Date, "yyyy-MM-dd"),
                debit,
                credit,
                balance));
        }

        return movements;
    }

    public static string SanitizeTrading212Statement(string dataJson, string seed)
    {
        var root = JsonNode.Parse(dataJson) as JsonObject
            ?? throw new InvalidDataException(
                "The Trading212 statement data must be a JSON object.");
        var values = new DeterministicSyntheticValueGenerator(seed);
        var recordIndex = 0;

        foreach (var sectionName in Trading212Sections)
        {
            SanitizeTrading212Section(root, sectionName, values, ref recordIndex);
        }

        return root.ToJsonString();
    }

    public static Guid CreateStableGuid(string seed, string purpose, int index = 0)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes($"{seed}|{purpose}|{index}"));
        return new Guid(bytes.AsSpan(0, 16));
    }

    private static void SanitizeTrading212Section(
        JsonObject root,
        string sectionName,
        DeterministicSyntheticValueGenerator values,
        ref int recordIndex)
    {
        if (root[sectionName] is not JsonArray tables)
        {
            throw new InvalidDataException(
                $"The Trading212 statement is missing the '{sectionName}' section.");
        }

        foreach (var tableNode in tables)
        {
            if (tableNode is not JsonObject table ||
                table["records"] is not JsonArray records)
            {
                throw new InvalidDataException(
                    $"The Trading212 '{sectionName}' section contains an invalid table.");
            }

            foreach (var recordNode in records)
            {
                if (recordNode is not JsonObject record)
                {
                    throw new InvalidDataException(
                        $"The Trading212 '{sectionName}' section contains an invalid record.");
                }

                SanitizeTrading212Record(record, values, ref recordIndex);
            }
        }
    }

    private static void SanitizeTrading212Record(
        JsonObject record,
        DeterministicSyntheticValueGenerator values,
        ref int recordIndex)
    {
        recordIndex++;
        foreach (var property in record.ToArray())
        {
            if (property.Value is null || IsTemporalField(property.Key))
            {
                continue;
            }

            record[property.Key] = CreateSyntheticTrading212Value(
                property.Key,
                property.Value,
                recordIndex,
                values);
        }
    }

    private static JsonValue? CreateSyntheticTrading212Value(
        string fieldName,
        JsonNode sourceValue,
        int recordIndex,
        DeterministicSyntheticValueGenerator values)
    {
        var name = fieldName.ToLowerInvariant();
        var sourceText = sourceValue.ToString();

        if (name is "direction" or "type")
        {
            return JsonValue.Create(sourceText);
        }

        if (name is "instrument" or "asset_name")
        {
            return JsonValue.Create($"Demo asset {recordIndex:D4}");
        }

        if (name == "asset_symbol")
        {
            return JsonValue.Create($"DAS{recordIndex:D4}");
        }

        if (name == "isin")
        {
            return JsonValue.Create($"DEMO{recordIndex:D8}");
        }

        if (name is "order_id" or "execution_id")
        {
            return JsonValue.Create($"DEMO-{recordIndex:D8}");
        }

        if (name == "issuer_country")
        {
            return JsonValue.Create("PT");
        }

        if (name == "eligible_assets")
        {
            return JsonValue.Create("Demo asset");
        }

        if (name is "execution_venue" or "session" or "order_type")
        {
            return JsonValue.Create("Demo");
        }

        var amount = GetSyntheticAmount(name, values);
        return CreateJsonValue(sourceValue, amount);
    }

    private static bool IsTemporalField(string fieldName)
    {
        var name = fieldName.ToLowerInvariant();
        return name.Contains("date", StringComparison.Ordinal) ||
               name is "time";
    }

    private static decimal GetSyntheticAmount(
        string fieldName,
        DeterministicSyntheticValueGenerator values)
    {
        if (fieldName.Contains("rate", StringComparison.Ordinal))
        {
            return values.NextDecimal(0.1m, 2m, 4);
        }

        if (fieldName.Contains("quantity", StringComparison.Ordinal))
        {
            return values.NextDecimal(0.01m, 100m, 6);
        }

        if (fieldName.Contains("percent", StringComparison.Ordinal) ||
            fieldName.Contains("tax_rate", StringComparison.Ordinal))
        {
            return values.NextDecimal(0m, 35m);
        }

        return values.NextDecimal(1m, 10000m);
    }

    private static JsonValue CreateJsonValue(JsonNode sourceValue, decimal amount)
    {
        if (sourceValue is JsonValue jsonValue && jsonValue.TryGetValue<string>(out _))
        {
            return JsonValue.Create(amount.ToString(CultureInfo.InvariantCulture));
        }

        return JsonValue.Create(amount);
    }

    private static DateTime RequireDate(string? value, string format)
    {
        if (!DateTime.TryParseExact(
                value,
                format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            throw new InvalidDataException(
                "An extracted document contains a date in an unsupported format.");
        }

        return date;
    }

    private sealed class BankStatementData
    {
        public List<BankTransactionData> Transactions { get; set; } = [];
    }

    private sealed record BankTransactionData(
     string? Date,
     string? ValueDate,
     string? Type);

    private sealed record PensionFundData(
        string? Date);

    private sealed record PensionInsuranceData(
        string? Receipt,
        string? Date,
        decimal? Debit,
        decimal? Credit);
}

public sealed record SyntheticBankStatement(
    decimal InitialBalance,
    decimal FinalBalance,
    IReadOnlyList<SyntheticBankTransaction> Transactions);

public sealed record SyntheticBankTransaction(
    DateTime Date,
    DateTime ValueDate,
    string Description,
    decimal Amount,
    string Type,
    decimal Balance);

public sealed record SyntheticPensionFundMovement(
    DateTime Date,
    decimal Quantity,
    decimal UnitPrice,
    decimal Valuation);

public sealed record SyntheticPensionInsuranceMovement(
    string Movement,
    string? Receipt,
    DateTime Date,
    decimal Debit,
    decimal Credit,
    decimal Balance);
