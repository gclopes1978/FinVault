using System.Text.Json;

namespace Gclopes.FinVault.Investments.Services.Implementations.Trading212;

public static class Trading212StatementValidator
{
    private static readonly string[] RequiredSections =
    [
        "investTransactions",
        "investPositions",
        "investCashTransactions",
        "dividends",
        "cryptoTransactions",
        "cryptoPositions",
        "cryptoCashTransactions"
    ];

   

    public static int ValidateAndCount(JsonElement data)
    {
        if (data.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException(
                "Trading212 statement data must be a JSON object.",
                nameof(data));
        }

        var totalRecords = 0;

        foreach (var sectionName in RequiredSections)
        {
            totalRecords += ValidateSection(data, sectionName);
        }

        return totalRecords;
    }

    private static int ValidateSection(
        JsonElement data,
        string sectionName)
    {
        if (!data.TryGetProperty(sectionName, out var section))
        {
            throw new ArgumentException(
                $"Trading212 statement is missing the '{sectionName}' section.");
        }

        if (section.ValueKind != JsonValueKind.Array)
        {
            throw new ArgumentException(
                $"The '{sectionName}' section must be an array.");
        }

        var sectionRecordCount = 0;

        foreach (var table in section.EnumerateArray())
        {
            if (table.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException(
                    $"Every entry in '{sectionName}' must be an object.");
            }

            if (!table.TryGetProperty("records", out var records))
            {
                throw new ArgumentException(
                    $"A table in '{sectionName}' is missing the 'records' property.");
            }

            if (records.ValueKind != JsonValueKind.Array)
            {
                throw new ArgumentException(
                    $"The 'records' property in '{sectionName}' must be an array.");
            }

            foreach (var record in records.EnumerateArray())
            {
                if (record.ValueKind != JsonValueKind.Object)
                {
                    throw new ArgumentException(
                        $"Every record in '{sectionName}' must be an object.");
                }

                sectionRecordCount++;
            }
        }

        return sectionRecordCount;
    }
}