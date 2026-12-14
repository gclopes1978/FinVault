using System.Text.Json;
using Gclopes.FinVault.CurrentAccount.Data;
using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Data.Entities;
using Gclopes.FinVault.Investments.Services.Implementations.Trading212;
using Gclopes.FinVault.Investments.Services.Interfaces;
using Gclopes.FinVault.PensionPlans.Data;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CurrentAccountDbContext = Gclopes.FinVault.CurrentAccount.Data.CurrentAccountDbContext;
using PensionPlansDbContext = Gclopes.FinVault.PensionPlans.Data.PensionPlansDbContext;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

public sealed class DemoPortfolioSeedService(
    CurrentAccountDbContext currentAccountDb,
    PensionPlansDbContext pensionPlansDb,
    InvestmentsDbContext investmentsDb,
    IXtbExcelImporter xtbExcelImporter,
    Trading212StatementPersistence trading212Persistence,
    IOptions<SyntheticPortfolioOptions> options,
    ILogger<DemoPortfolioSeedService> logger) : IDemoPortfolioSeedService
{
    private readonly string _userId = options.Value.DemoUserId;
    private readonly string _inputDirectory = PathResolver.ResolveExistingDirectory(
        options.Value.InputDirectory);

    public async Task<int> SeedPdfAsync(
        InputDocument document,
        string extractedDataJson,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrWhiteSpace(extractedDataJson);
        cancellationToken.ThrowIfCancellationRequested();

        var seed = CreateDocumentSeed(document);
        var insertedCount = document.DocumentType switch
        {
            InputDocumentType.CurrentAccount => await SeedCurrentAccountAsync(
                seed,
                extractedDataJson,
                cancellationToken),
            InputDocumentType.PensionFund => await SeedPensionFundAsync(
                seed,
                extractedDataJson,
                cancellationToken),
            InputDocumentType.PensionInsurance => await SeedPensionInsuranceAsync(
                seed,
                extractedDataJson,
                cancellationToken),
            InputDocumentType.Trading212 => await SeedTrading212Async(
                seed,
                extractedDataJson,
                cancellationToken),
            _ => throw new ArgumentOutOfRangeException(
                nameof(document),
                document.DocumentType,
                "The document category is not supported for PDF seeding.")
        };

        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Processed synthetic seed data for {DocumentType}; {RecordCount} records were handled.",
                document.DocumentType,
                insertedCount);
        }

        return insertedCount;
    }

    public async Task<int> SeedXtbAsync(
        InputDocument document,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        cancellationToken.ThrowIfCancellationRequested();

        await using var stream = File.OpenRead(document.FilePath);
        var workbook = await xtbExcelImporter.ParseAsync(stream, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var seed = CreateDocumentSeed(document);
        var values = new DeterministicSyntheticValueGenerator(seed);
        var existingOperationIds = await investmentsDb.XtbCashOperations
            .Where(item => item.UserId == _userId)
            .Select(item => item.OperationId)
            .ToHashSetAsync(cancellationToken);
        var existingClosedPositionIds = await investmentsDb.XtbClosedPositions
            .Where(item => item.UserId == _userId)
            .Select(item => item.PositionId)
            .ToHashSetAsync(cancellationToken);
        var existingOpenPositionIds = await investmentsDb.XtbOpenPositions
            .Where(item => item.UserId == _userId)
            .Select(item => item.InstrumentPosition)
            .ToHashSetAsync(cancellationToken);

        var closedPositions = workbook.ClosedPositions
            .Select((position, index) => (Position: position, Index: index))
            .Where(item => !existingClosedPositionIds.Contains(
                DemoId(seed, "closed", item.Index)))
            .ToList();
        var openPositions = workbook.OpenPositions
            .Select((position, index) => (Position: position, Index: index))
            .Where(item => !existingOpenPositionIds.Contains(
                DemoId(seed, "open", item.Index)))
            .ToList();
        var cashOperations = workbook.CashOperations
            .Select((operation, index) => (Operation: operation, Index: index))
            .Where(item => !existingOperationIds.Contains(
                DemoId(seed, "cash", item.Index)))
            .ToList();

        var importedAtUtc = TimeProvider.System.GetUtcNow().UtcDateTime;
        foreach (var item in closedPositions)
        {
            SanitizeClosedPosition(item.Position, item.Index, seed, values, importedAtUtc);
        }

        foreach (var item in openPositions)
        {
            SanitizeOpenPosition(item.Position, item.Index, seed, values, importedAtUtc);
        }

        foreach (var item in cashOperations)
        {
            SanitizeCashOperation(item.Operation, item.Index, seed, values, importedAtUtc);
        }

        await investmentsDb.XtbClosedPositions.AddRangeAsync(
            closedPositions.Select(item => item.Position),
            cancellationToken);
        await investmentsDb.XtbOpenPositions.AddRangeAsync(
            openPositions.Select(item => item.Position),
            cancellationToken);
        await investmentsDb.XtbCashOperations.AddRangeAsync(
            cashOperations.Select(item => item.Operation),
            cancellationToken);

        var count = await investmentsDb.SaveChangesAsync(cancellationToken);
        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Processed synthetic seed data for {DocumentType}; {RecordCount} records were handled.",
                document.DocumentType,
                count);
        }
        
        return count;
    }

    private async Task<int> SeedCurrentAccountAsync(
        string seed,
        string dataJson,
        CancellationToken cancellationToken)
    {
        var statementId = SyntheticDataSanitizer.CreateStableGuid(seed, "bank-statement");
        var exists = await currentAccountDb.BankStatements.AnyAsync(
            item => item.Id == statementId && item.UserId == _userId,
            cancellationToken);
        if (exists)
        {
            return 0;
        }

        var synthetic = SyntheticDataSanitizer.SanitizeBankStatement(dataJson, seed);
        var statement = new BankStatement
        {
            Id = statementId,
            UserId = _userId,
            InitialBalance = synthetic.InitialBalance,
            FinalBalance = synthetic.FinalBalance,
            ProcessedAt = TimeProvider.System.GetUtcNow().UtcDateTime
        };

        foreach (var (transaction, index) in synthetic.Transactions.Select((item, index) => (item, index)))
        {
            statement.Movements.Add(new Movement
            {
                Id = SyntheticDataSanitizer.CreateStableGuid(seed, "bank-movement", index),
                UserId = _userId,
                BankStatementId = statementId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Balance = transaction.Balance,
                Description = transaction.Description,
                TransactionDate = transaction.Date,
                ValueDate = transaction.ValueDate,
                CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime
            });
        }

        currentAccountDb.BankStatements.Add(statement);
        await currentAccountDb.SaveChangesAsync(cancellationToken);
        return statement.Movements.Count;
    }

    private async Task<int> SeedPensionFundAsync(
        string seed,
        string dataJson,
        CancellationToken cancellationToken)
    {
        var id = SyntheticDataSanitizer.CreateStableGuid(seed, "pension-fund");
        var exists = await pensionPlansDb.PensionFundMovement.AnyAsync(
            item => item.Id == id && item.UserId == _userId,
            cancellationToken);
        if (exists)
        {
            return 0;
        }

        var movement = SyntheticDataSanitizer.SanitizePensionFund(dataJson, seed);
        pensionPlansDb.PensionFundMovement.Add(new PensionFundMovementEntity
        {
            Id = id,
            UserId = _userId,
            Date = movement.Date,
            Quantity = movement.Quantity,
            UnitPrice = movement.UnitPrice,
            Valuation = movement.Valuation,
            CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime
        });

        return await pensionPlansDb.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> SeedPensionInsuranceAsync(
        string seed,
        string dataJson,
        CancellationToken cancellationToken)
    {
        var movements = SyntheticDataSanitizer.SanitizePensionInsurance(dataJson, seed);
        var entities = movements.Select((movement, index) => new PensionInsuranceMovementEntity
        {
            Id = SyntheticDataSanitizer.CreateStableGuid(seed, "pension-insurance", index),
            UserId = _userId,
            Movement = movement.Movement,
            Receipt = movement.Receipt,
            Date = movement.Date,
            Debit = movement.Debit,
            Credit = movement.Credit,
            Balance = movement.Balance,
            CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime
        }).ToList();

        var ids = entities.Select(entity => entity.Id).ToHashSet();
        var existingIds = await pensionPlansDb.PensionInsuranceMovement
            .Where(entity => entity.UserId == _userId && ids.Contains(entity.Id))
            .Select(entity => entity.Id)
            .ToHashSetAsync(cancellationToken);
        var newEntities = entities
            .Where(entity => !existingIds.Contains(entity.Id))
            .ToList();

        if (newEntities.Count == 0)
        {
            return 0;
        }

        pensionPlansDb.PensionInsuranceMovement.AddRange(newEntities);
        return await pensionPlansDb.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> SeedTrading212Async(
        string seed,
        string dataJson,
        CancellationToken cancellationToken)
    {
        var syntheticJson = SyntheticDataSanitizer.SanitizeTrading212Statement(
            dataJson,
            seed);
        using var syntheticDocument = JsonDocument.Parse(syntheticJson);
        var data = syntheticDocument.RootElement;
        var recordCount = Trading212StatementValidator.ValidateAndCount(data);
        var records = Trading212StatementExtractor.Extract(data);
        var sourceDocumentId = $"demo-{SyntheticDataSanitizer.CreateStableGuid(seed, "trading212"):N}";

        await trading212Persistence.SaveAsync(
            _userId,
            sourceDocumentId,
            syntheticJson,
            records,
            cancellationToken);

        return recordCount;
    }

    private string CreateDocumentSeed(InputDocument document)
    {
        var relativePath = Path.GetRelativePath(_inputDirectory, document.FilePath)
            .Replace('\\', '/');
        return $"{_userId}|{document.DocumentType}|{relativePath}";
    }

    private void SanitizeClosedPosition(
        XtbClosedPosition position,
        int index,
        string seed,
        DeterministicSyntheticValueGenerator values,
        DateTime createdAtUtc)
    {
        position.UserId = _userId;
        position.PositionId = DemoId(seed, "closed", index);
        position.Instrument = $"Demo Instrument {index + 1:D3}";
        position.Ticker = $"DMI{index + 1:D3}";
        position.Product = $"Demo Product {index % 5 + 1}";
        position.Comment = ReplaceOptionalText(position.Comment, "Demo trade");
        position.CloseOrigin = ReplaceOptionalText(position.CloseOrigin, "Demo");
        position.Volume = values.NextDecimal(0.01m, 100m, 4);
        position.OpenPrice = values.NextDecimal(1m, 1000m);
        position.ClosePrice = values.NextDecimal(1m, 1000m);
        position.ProfitLoss = values.NextDecimal(-500m, 1000m);
        position.GrossProfit = values.NextDecimal(-500m, 1000m);
        position.PurchaseValue = values.NextDecimal(10m, 10000m);
        position.SaleValue = values.NextDecimal(10m, 10000m);
        position.StopLoss = ReplaceOptionalAmount(position.StopLoss, values, 1m, 1000m);
        position.TakeProfit = ReplaceOptionalAmount(position.TakeProfit, values, 1m, 1000m);
        position.Commission = values.NextDecimal(0m, 50m);
        position.Margin = values.NextDecimal(0m, 1000m);
        position.Swap = values.NextDecimal(-20m, 20m);
        position.Rollover = values.NextDecimal(-20m, 20m);
        position.OpenConversionRate = ReplaceOptionalAmount(
            position.OpenConversionRate,
            values,
            0.5m,
            2m,
            6);
        position.CloseConversionRate = ReplaceOptionalAmount(
            position.CloseConversionRate,
            values,
            0.5m,
            2m,
            6);
        position.CreatedAt = createdAtUtc;
    }

    private void SanitizeOpenPosition(
        XtbOpenPosition position,
        int index,
        string seed,
        DeterministicSyntheticValueGenerator values,
        DateTime createdAtUtc)
    {
        position.UserId = _userId;
        position.InstrumentPosition = DemoId(seed, "open", index);
        position.Ticker = $"DMI{index + 1:D3}";
        position.Product = $"Demo Product {index % 5 + 1}";
        position.Volume = values.NextDecimal(0.01m, 100m, 4);
        position.Value = values.NextDecimal(10m, 10000m);
        position.CurrentPrice = values.NextDecimal(1m, 1000m);
        position.OpenPrice = values.NextDecimal(1m, 1000m);
        position.StopLoss = ReplaceOptionalAmount(position.StopLoss, values, 1m, 1000m);
        position.TakeProfit = ReplaceOptionalAmount(position.TakeProfit, values, 1m, 1000m);
        position.NetProfitPercent = ReplaceOptionalAmount(
            position.NetProfitPercent,
            values,
            -50m,
            100m);
        position.NetProfit = values.NextDecimal(-500m, 1000m);
        position.GrossProfit = values.NextDecimal(-500m, 1000m);
        position.Margin = values.NextDecimal(0m, 1000m);
        position.OpenCommission = values.NextDecimal(0m, 50m);
        position.Swap = values.NextDecimal(-20m, 20m);
        position.Rollover = values.NextDecimal(-20m, 20m);
        position.CreatedAt = createdAtUtc;
    }

    private void SanitizeCashOperation(
        XtbCashOperation operation,
        int index,
        string seed,
        DeterministicSyntheticValueGenerator values,
        DateTime createdAtUtc)
    {
        operation.UserId = _userId;
        operation.OperationId = DemoId(seed, "cash", index);
        operation.Instrument = $"Demo Instrument {index + 1:D3}";
        operation.Ticker = $"DMI{index + 1:D3}";
        operation.Product = $"Demo Product {index % 5 + 1}";
        operation.Comment = ReplaceOptionalText(operation.Comment, "Demo operation");
        operation.PositionId = ReplaceOptionalText(
            operation.PositionId,
            DemoId(seed, "cash-position", index));
        operation.Amount = values.NextDecimal(1m, 5000m);
        operation.CreatedAt = createdAtUtc;
    }

    private static decimal? ReplaceOptionalAmount(
        decimal? source,
        DeterministicSyntheticValueGenerator values,
        decimal minimum,
        decimal maximum,
        int decimalPlaces = 2)
    {
        if (!source.HasValue)
        {
            return null;
        }

        return values.NextDecimal(minimum, maximum, decimalPlaces);
    }

    private static string? ReplaceOptionalText(string? source, string replacement)
    {
        if (source is null)
        {
            return null;
        }

        return replacement;
    }

    private static string DemoId(string seed, string purpose, int index) =>
        $"DEMO-{SyntheticDataSanitizer.CreateStableGuid(seed, purpose, index):N}";
}
