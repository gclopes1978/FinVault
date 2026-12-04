using ClosedXML.Excel;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Infrastructure.Xtb;

internal static class XtbTestWorkbookFactory
{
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

    public static XLWorkbook CreateValidWorkbook()
    {
        var workbook = new XLWorkbook();

        CreateClosedPositionsWorksheet(workbook);
        CreateCashOperationsWorksheet(workbook);
        CreateOpenPositionsWorksheet(workbook);

        return workbook;
    }

    public static XLWorkbook CreateWorkbookWithoutWorksheet(string worksheetName)
    {
        var workbook = CreateValidWorkbook();
        workbook.Worksheet(worksheetName).Delete();

        return workbook;
    }

    public static XLWorkbook CreateWorkbookWithInvalidHeaders(string worksheetName)
    {
        var workbook = CreateValidWorkbook();
        workbook.Worksheet(worksheetName).Cell(5, 1).Value = "Invalid header";

        return workbook;
    }

    public static XLWorkbook CreateWorkbookWithoutRecords(string worksheetName)
    {
        var workbook = CreateValidWorkbook();
        var worksheet = workbook.Worksheet(worksheetName);

        var lastUsedRow = worksheet.LastRowUsed();

        if (lastUsedRow is not null && lastUsedRow.RowNumber() >= 6)
        {
            worksheet.Rows(6, lastUsedRow.RowNumber()).Delete();
        }

        return workbook;
    }

    public static string CreateTemporaryWorkbook(XLWorkbook workbook)
    {
        var filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.xlsx");

        using (workbook)
        {
            workbook.SaveAs(filePath);
        }

        return filePath;
    }

    private static void CreateClosedPositionsWorksheet(XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add("Closed Positions");

        WriteHeaders(worksheet, ClosedPositionHeaders);

        WriteRow(worksheet, 6,
            "Synthetic instrument A", "SYN001", "ETF", "Buy",
            "1", "100", "2026-01-01", "110", "2026-02-01",
            "Synthetic product A");

        WriteRow(worksheet, 7,
            "Synthetic instrument B", "SYN002", "ETC", "Sell",
            "2", "200", "2026-01-01", "190", "2026-02-01",
            "Synthetic product B");
    }

    private static void CreateCashOperationsWorksheet(XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add("Cash Operations");

        WriteHeaders(worksheet, CashOperationHeaders);

        var operationTypes = new[]
        {
            "Stock purchase",
            "Stock sell",
            "Transfer",
            "Subaccount transfer",
            "Deposit",
            "Free funds interest",
            "Free funds interest tax"
        };

        for (var index = 0; index < operationTypes.Length; index++)
        {
            var row = worksheet.Row(index + 6);

            row.Cell(1).Value = operationTypes[index];
            row.Cell(4).Value = "ETF";
            row.Cell(5).Value = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            row.Cell(9).Value = string.Empty;
        }
    }

    private static void CreateOpenPositionsWorksheet(XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add("Open Positions");

        WriteHeaders(worksheet, OpenPositionHeaders);

        worksheet.Cell(6, 1).Value = "Synthetic product C";
        worksheet.Cell(6, 1).Style.Font.Bold = true;

        WriteOpenPositionRow(worksheet, 7, "ETF", "Buy");
        WriteOpenPositionRow(worksheet, 8, "ETF", "Buy");
    }

    private static void WriteOpenPositionRow(
        IXLWorksheet worksheet,
        int rowNumber,
        string category,
        string positionType)
    {
        worksheet.Cell(rowNumber, 4).Value = category;
        worksheet.Cell(rowNumber, 5).Value = positionType;
    }

    private static void WriteHeaders(
        IXLWorksheet worksheet,
        string[] headers)
    {
        for (var index = 0; index < headers.Length; index++)
        {
            worksheet.Cell(5, index + 1).Value = headers[index];
        }
    }

    private static void WriteRow(
        IXLWorksheet worksheet,
        int rowNumber,
        params string[] values)
    {
        for (var index = 0; index < values.Length; index++)
        {
            worksheet.Cell(rowNumber, index + 1).Value = values[index];
        }
    }

}