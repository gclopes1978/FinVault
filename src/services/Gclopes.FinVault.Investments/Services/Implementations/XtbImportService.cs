using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.Investments.Services.Implementations;

public sealed class XtbImportService(
    FinVaultInvestmentsDb dbContext,
    IXtbExcelImporter xtbExcelImporter,
    ILogger<XtbImportService> logger) : IXtbImportService
{
    public async Task<int> ImportAsync(
        string userId,
        Stream xlsxStream,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("UserId is required.", nameof(userId));
        }

        var workbook = await xtbExcelImporter.ParseAsync(
            xlsxStream,
            cancellationToken);

        var existingOperationIds = await dbContext.XtbCashOperations
            .Where(x => x.UserId == userId)
            .Select(x => x.OperationId)
            .ToHashSetAsync(cancellationToken);

        var existingPositionIds = await dbContext.XtbClosedPositions
            .Where(x => x.UserId == userId)
            .Select(x => x.PositionId)
            .ToHashSetAsync(cancellationToken);

        var existingInstrumentPositions = await dbContext.XtbOpenPositions
            .Where(x => x.UserId == userId)
            .Select(x => x.InstrumentPosition)
            .ToHashSetAsync(cancellationToken);

        var newCashOperations = workbook.CashOperations
            .Where(x => !existingOperationIds.Contains(x.OperationId))
            .ToList();

        var newClosedPositions = workbook.ClosedPositions
            .Where(x => !existingPositionIds.Contains(x.PositionId))
            .ToList();

        var newOpenPositions = workbook.OpenPositions
            .Where(x => !existingInstrumentPositions.Contains(x.InstrumentPosition))
            .ToList();

        var importedAtUtc = DateTime.UtcNow;

        foreach (var operation in newCashOperations)
        {
            operation.UserId = userId;
            operation.CreatedAt = importedAtUtc;
        }

        foreach (var position in newClosedPositions)
        {
            position.UserId = userId;
            position.CreatedAt = importedAtUtc;
        }

        foreach (var position in newOpenPositions)
        {
            position.UserId = userId;
            position.CreatedAt = importedAtUtc;
        }

        await dbContext.XtbCashOperations.AddRangeAsync(
            newCashOperations,
            cancellationToken);

        await dbContext.XtbClosedPositions.AddRangeAsync(
            newClosedPositions,
            cancellationToken);

        await dbContext.XtbOpenPositions.AddRangeAsync(
            newOpenPositions,
            cancellationToken);

        var importedCount = await dbContext.SaveChangesAsync(
            cancellationToken);
        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Successfully imported {Count} new records from XTB Excel for user {UserId}.",
                importedCount,
                userId);
        }
        
        return importedCount;
    }
}