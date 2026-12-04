using ClosedXML.Excel;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;
using System.Collections.ObjectModel;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Xtb;

public sealed class XtbExcelExtractionService : IXtbExcelExtractionService
{
    private const string XlsxExtension = ".xlsx";

    private static readonly string[] ClosedPositionHeaders =
    [
        "Instrument", "Ticker", "Category", "Type", "Volume",
        "Open Price", "Open Time (UTC)", "Close Price", "Close Time (UTC)",
        "Product", "Profit/Loss", "Gross Profit", "Purchase Value",
        "Sale Value", "Stop Loss", "Take Profit", "Commission",
        "Margin", "Swap", "Rollover", "Open Conversion Rate",
        "Close Conversion Rate", "Close Origin", "Position ID", "Comment"
    ];

    private static readonly string[] CashOperationHeaders =
    [
        "Type", "Instrument", "Ticker", "Category", "Time",
        "Amount", "ID", "Comment", "Product", "Position ID"
    ];

    private static readonly string[] OpenPositionHeaders =
    [
        "Product", "Instrument/Position", "Ticker", "Category", "Type",
        "Volume", "Value", "Current price", "Open price",
        "Open time (UTC)", "Stop Loss", "Take Profit", "Net Profit %",
        "Net Profit", "Gross Profit", "Margin", "Open Commission",
        "Swap", "Rollover"
    ];

    public Task<XtbExtractionResult> ExtractAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        cancellationToken.ThrowIfCancellationRequested();

        if (!string.Equals(
                Path.GetExtension(filePath),
                XlsxExtension,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Only XLSX files are supported.",
                nameof(filePath));
        }

        var absoluteFilePath = Path.GetFullPath(filePath);

        if (!File.Exists(absoluteFilePath))
        {
            throw new FileNotFoundException(
                "The XTB workbook was not found.",
                absoluteFilePath);
        }

        using var workbook = new XLWorkbook(absoluteFilePath);

        cancellationToken.ThrowIfCancellationRequested();

        var closedPositions = ReadClosedPositions(
            GetRequiredWorksheet(workbook, "Closed Positions"),
            cancellationToken);

        var cashOperations = ReadCashOperations(
            GetRequiredWorksheet(workbook, "Cash Operations"),
            cancellationToken);

        var openPositions = ReadOpenPositions(
            GetRequiredWorksheet(workbook, "Open Positions"),
            cancellationToken);

        ValidateRecordsExist(
            closedPositions.Count,
            cashOperations.Count,
            openPositions.Count);

        var result = new XtbExtractionResult(
            ClosedPositionsCount: closedPositions.Count,
            CashOperationsCount: cashOperations.Count,
            OpenPositionsCount: openPositions.Count,
            ClosedPositions: GroupPositions(closedPositions),
            OpenPositions: GroupPositions(openPositions),
            CashOperations: GroupCashOperations(cashOperations));

        return Task.FromResult(result);
    }

    private static IXLWorksheet GetRequiredWorksheet(
        XLWorkbook workbook,
        string worksheetName)
    {
        if (!workbook.TryGetWorksheet(worksheetName, out var worksheet))
        {
            throw new InvalidDataException(
                $"The required worksheet '{worksheetName}' is missing.");
        }

        return worksheet;
    }

    private static List<PositionRecord> ReadClosedPositions(
        IXLWorksheet worksheet,
        CancellationToken cancellationToken)
    {
        ValidateHeaders(worksheet, ClosedPositionHeaders);

        var records = new List<PositionRecord>();

        foreach (var row in worksheet.RowsUsed().Where(row => row.RowNumber() >= 6))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (row.IsEmpty())
            {
                continue;
            }

            var positionType = row.Cell(4).GetString().Trim();

            if (positionType.Length == 0)
            {
                continue;
            }

            var categoryValue = row.Cell(3).GetString().Trim();
            var productValue = row.Cell(10).GetString().Trim();

            if (string.IsNullOrWhiteSpace(categoryValue)
                || string.IsNullOrWhiteSpace(productValue))
            {
                throw new InvalidDataException(
                    $"A closed position in worksheet '{worksheet.Name}' has an empty category or product.");
            }

            records.Add(new PositionRecord(
                NormalizeCategory(categoryValue),
                productValue,
                NormalizePositionType(positionType)));
        }

        return records;
    }

    private static List<CashOperationRecord> ReadCashOperations(
        IXLWorksheet worksheet,
        CancellationToken cancellationToken)
    {
        ValidateHeaders(worksheet, CashOperationHeaders);

        var records = new List<CashOperationRecord>();

        foreach (var row in worksheet.RowsUsed().Where(row => row.RowNumber() >= 6))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (row.IsEmpty())
            {
                continue;
            }

            if (row.Cell(5).IsEmpty())
            {
                continue;
            }

            var product = row.Cell(9).GetString().Trim();

            records.Add(new CashOperationRecord(
                NormalizeOperationType(row.Cell(1).GetString()),
                NormalizeCategory(row.Cell(4).GetString()),
                string.IsNullOrWhiteSpace(product) ? "Not applicable" : product));
        }

        return records;
    }

    private static List<PositionRecord> ReadOpenPositions(
        IXLWorksheet worksheet,
        CancellationToken cancellationToken)
    {
        ValidateHeaders(worksheet, OpenPositionHeaders);

        var records = new List<PositionRecord>();
        var currentProduct = string.Empty;

        foreach (var row in worksheet.RowsUsed().Where(row => row.RowNumber() >= 6))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (row.IsEmpty())
            {
                continue;
            }

            var productCell = row.Cell(1);
            var positionType = row.Cell(5).GetString().Trim();
            var productName = productCell.GetString().Trim();

            // A bold row with no position type identifies a product group.
            if (IsProductGroupHeader(productCell, positionType, productName))
            {
                currentProduct = productName;
                continue;
            }

            if (positionType.Length == 0)
            {
                continue;
            }

            if (currentProduct.Length == 0)
            {
                throw new InvalidDataException(
                    $"An open position in worksheet '{worksheet.Name}' has no preceding product group.");
            }

            var categoryValue = row.Cell(4).GetString().Trim();

            if (string.IsNullOrWhiteSpace(categoryValue))
            {
                throw new InvalidDataException(
                    $"An open position in worksheet '{worksheet.Name}' has an empty category.");
            }

            records.Add(new PositionRecord(
                NormalizeCategory(categoryValue),
                currentProduct,
                NormalizePositionType(positionType)));
        }

        return records;
    }

    private static bool IsProductGroupHeader(
        IXLCell productCell,
        string positionType,
        string productName)
    {
        return positionType.Length == 0
            && productName.Length > 0
            && productCell.Style.Font.Bold;
    }

    private static ReadOnlyCollection<XtbPositionGroup> GroupPositions(
        IReadOnlyCollection<PositionRecord> records)
    {
        var productLabels = CreateProductLabels(
            records.Select(record => record.Product));

        return records
            .GroupBy(record => new
            {
                record.Category,
                Product = productLabels[record.Product],
                record.PositionType
            })
            .Select(group => new XtbPositionGroup(
                group.Key.Category,
                group.Key.Product,
                group.Key.PositionType,
                group.Count()))
            .ToList()
            .AsReadOnly();
    }

    private static ReadOnlyCollection<XtbCashOperationGroup> GroupCashOperations(
        IReadOnlyCollection<CashOperationRecord> records)
    {
        var productLabels = CreateProductLabels(
            records.Select(record => record.Product));

        return records
            .GroupBy(record => new
            {
                record.OperationType,
                record.Category,
                Product = productLabels[record.Product]
            })
            .Select(group => new XtbCashOperationGroup(
                group.Key.OperationType,
                group.Key.Category,
                group.Key.Product,
                group.Count()))
            .ToList()
            .AsReadOnly();
    }

    private static Dictionary<string, string> CreateProductLabels(
        IEnumerable<string> products)
    {
        var uniqueProducts = products
            .Select(product => product.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(product => product, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return uniqueProducts
            .Select((product, index) => new
            {
                Product = product,
                Label = $"Product {index + 1}"
            })
            .ToDictionary(
                item => item.Product,
                item => item.Label,
                StringComparer.OrdinalIgnoreCase);
    }

    private static string NormalizeCategory(string value)
    {
        return value.Trim().ToUpperInvariant() switch
        {
            "ETF" => "ETF",
            "ETC" => "ETC",
            _ => "Other"
        };
    }

    private static string NormalizePositionType(string value)
    {
        return value.Trim().ToUpperInvariant() switch
        {
            "BUY" => "Buy",
            "SELL" => "Sell",
            _ => "Other"
        };
    }

    private static string NormalizeOperationType(string value)
    {
        return value.Trim().ToUpperInvariant() switch
        {
            "STOCK PURCHASE" => "Stock purchase",
            "STOCK SELL" => "Stock sell",
            "TRANSFER" => "Transfer",
            "SUBACCOUNT TRANSFER" => "Subaccount transfer",
            "DEPOSIT" => "Deposit",
            "FREE FUNDS INTEREST" => "Interest",
            "FREE FUNDS INTEREST TAX" => "Interest tax",
            _ => "Other"
        };
    }

    private static void ValidateHeaders(
        IXLWorksheet worksheet,
        string[] expectedHeaders)
    {
        var headerRow = worksheet.Row(5);

        for (var index = 0; index < expectedHeaders.Length; index++)
        {
            var actualHeader = headerRow.Cell(index + 1).GetString().Trim();

            if (!string.Equals(
                    actualHeader,
                    expectedHeaders[index],
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    $"Unexpected header in worksheet '{worksheet.Name}', column {index + 1}.");
            }
        }
    }

    private static void ValidateRecordsExist(
        int closedPositionsCount,
        int cashOperationsCount,
        int openPositionsCount)
    {
        if (closedPositionsCount == 0
            || cashOperationsCount == 0
            || openPositionsCount == 0)
        {
            throw new InvalidDataException(
                "The XTB workbook must contain records in all three worksheets.");
        }
    }

    private sealed record PositionRecord(
        string Category,
        string Product,
        string PositionType);

    private sealed record CashOperationRecord(
        string OperationType,
        string Category,
        string Product);
}
