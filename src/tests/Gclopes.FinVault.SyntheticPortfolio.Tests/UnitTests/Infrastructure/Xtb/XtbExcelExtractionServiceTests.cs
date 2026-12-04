using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Xtb;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Infrastructure.Xtb;

public sealed class XtbExcelExtractionServiceTests
{
    private readonly XtbExcelExtractionService _service = new();

    [Fact]
    public async Task ExtractAsync_ValidWorkbook_ReturnsRecordsFromAllWorksheets()
    {
        var filePath = CreateTemporaryWorkbook();

        try
        {
            var result = await _service.ExtractAsync(
                filePath,
                CancellationToken.None);

            Assert.Equal(2, result.ClosedPositionsCount);
            Assert.Equal(7, result.CashOperationsCount);
            Assert.Equal(2, result.OpenPositionsCount);

            Assert.NotEmpty(result.ClosedPositions);
            Assert.NotEmpty(result.OpenPositions);
            Assert.NotEmpty(result.CashOperations);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_MultiplePositionsWithSameAttributes_GroupsPositions()
    {
        var filePath = CreateTemporaryWorkbook();

        try
        {
            var result = await _service.ExtractAsync(
                filePath,
                CancellationToken.None);

            var openPositionGroup = Assert.Single(result.OpenPositions);

            Assert.Equal("ETF", openPositionGroup.Category);
            Assert.Equal("Product 1", openPositionGroup.Product);
            Assert.Equal("Buy", openPositionGroup.PositionType);
            Assert.Equal(2, openPositionGroup.Count);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_ValidWorkbook_AnonymizesProductNames()
    {
        var filePath = CreateTemporaryWorkbook();

        try
        {
            var result = await _service.ExtractAsync(
                filePath,
                CancellationToken.None);

            var allProductNames = result.ClosedPositions
                .Select(group => group.Product)
                .Concat(result.OpenPositions.Select(group => group.Product))
                .Concat(result.CashOperations.Select(group => group.Product))
                .ToList();

            Assert.All(
                allProductNames,
                product => Assert.DoesNotContain(
                    "Synthetic product",
                    product,
                    StringComparison.OrdinalIgnoreCase));

            Assert.All(
                allProductNames.Where(product => product != "Not applicable"),
                product => Assert.StartsWith("Product ", product));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_ValidWorkbook_NormalizesAllOperationTypes()
    {
        var filePath = CreateTemporaryWorkbook();

        try
        {
            var result = await _service.ExtractAsync(
                filePath,
                CancellationToken.None);

            var operationTypes = result.CashOperations
                .Select(group => group.OperationType)
                .ToHashSet(StringComparer.Ordinal);

            var expectedOperationTypes = new[]
            {
                "Stock purchase",
                "Stock sell",
                "Transfer",
                "Subaccount transfer",
                "Deposit",
                "Interest",
                "Interest tax"
            };

            Assert.Equal(
                expectedOperationTypes.Length,
                operationTypes.Count);

            Assert.All(
                expectedOperationTypes,
                operationType => Assert.Contains(operationType, operationTypes));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_FileDoesNotExist_ThrowsFileNotFoundException()
    {
        var filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.xlsx");

        await Assert.ThrowsAsync<FileNotFoundException>(
            () => _service.ExtractAsync(filePath, CancellationToken.None));
    }

    [Fact]
    public async Task ExtractAsync_FileIsNotXlsx_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ExtractAsync("invalid.csv", CancellationToken.None));
    }

    [Fact]
    public async Task ExtractAsync_WorksheetIsMissing_ThrowsInvalidDataException()
    {
        var filePath = XtbTestWorkbookFactory.CreateTemporaryWorkbook(
            XtbTestWorkbookFactory.CreateWorkbookWithoutWorksheet("Cash Operations"));

        try
        {
            await Assert.ThrowsAsync<InvalidDataException>(
                () => _service.ExtractAsync(filePath, CancellationToken.None));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_HeadersAreInvalid_ThrowsInvalidDataException()
    {
        var filePath = XtbTestWorkbookFactory.CreateTemporaryWorkbook(
            XtbTestWorkbookFactory.CreateWorkbookWithInvalidHeaders("Closed Positions"));

        try
        {
            await Assert.ThrowsAsync<InvalidDataException>(
                () => _service.ExtractAsync(filePath, CancellationToken.None));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_WorksheetHasNoRecords_ThrowsInvalidDataException()
    {
        var filePath = XtbTestWorkbookFactory.CreateTemporaryWorkbook(
            XtbTestWorkbookFactory.CreateWorkbookWithoutRecords("Cash Operations"));

        try
        {
            await Assert.ThrowsAsync<InvalidDataException>(
                () => _service.ExtractAsync(filePath, CancellationToken.None));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ExtractAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.ExtractAsync(
                "valid.xlsx",
                cancellationTokenSource.Token));
    }
    private static string CreateTemporaryWorkbook()
    {
        var filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.xlsx");

        using var workbook = XtbTestWorkbookFactory.CreateValidWorkbook();

        workbook.SaveAs(filePath);

        return filePath;
    }
}