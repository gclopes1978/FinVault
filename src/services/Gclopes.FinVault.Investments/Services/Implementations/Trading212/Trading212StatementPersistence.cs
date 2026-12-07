using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.Investments.Services.Implementations.Trading212;

public sealed class Trading212StatementPersistence(
    FinVaultInvestmentsDb dbContext)
{
    public async Task SaveAsync(
        string userId,
        string sourceDocumentId,
        string dataJson,
        Trading212StatementRecords records,
        CancellationToken cancellationToken = default)
    {
        var importedAtUtc = DateTime.UtcNow;

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var statement = await dbContext.Trading212PdfStatements
            .SingleOrDefaultAsync(
                x => x.UserId == userId &&
                     x.SourceDocumentId == sourceDocumentId,
                cancellationToken);

        if (statement is null)
        {
            statement = new Trading212PdfStatement
            {
                UserId = userId,
                SourceDocumentId = sourceDocumentId,
                DataJson = dataJson,
                ImportedAtUtc = importedAtUtc
            };

            dbContext.Trading212PdfStatements.Add(statement);
        }
        else
        {
            statement.DataJson = dataJson;
            statement.ImportedAtUtc = importedAtUtc;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212Transactions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212Transactions,
            records.Transactions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212Positions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212Positions,
            records.Positions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212CashTransactions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212CashTransactions,
            records.CashTransactions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212Dividends.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212Dividends,
            records.Dividends,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212CryptoTransactions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212CryptoTransactions,
            records.CryptoTransactions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212CryptoPositions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212CryptoPositions,
            records.CryptoPositions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await ReplaceAsync(
            dbContext.Trading212CryptoCashTransactions.Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statement.Id),
            dbContext.Trading212CryptoCashTransactions,
            records.CryptoCashTransactions,
            userId,
            statement.Id,
            importedAtUtc,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task ReplaceAsync<T>(
    IQueryable<T> existingQuery,
    DbSet<T> dbSet,
    List<T> records,
    string userId,
    int statementId,
    DateTime importedAtUtc,
    CancellationToken cancellationToken)
    where T : Trading212StatementRecord
    {
        var existingRecords = await existingQuery.ToListAsync(cancellationToken);

        dbSet.RemoveRange(existingRecords);

        foreach (var record in records)
        {
            record.UserId = userId;
            record.Trading212PdfStatementId = statementId;
            record.CreatedAtUtc = importedAtUtc;
        }

        await dbSet.AddRangeAsync(records, cancellationToken);
    }
        
}