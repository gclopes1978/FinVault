using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Services.Interfaces;

namespace Gclopes.FinVault.Investments.Services.Implementations.Trading212;

public sealed class Trading212ImportService(
    Trading212StatementPersistence persistence,
    ILogger<Trading212ImportService> logger) : ITrading212ImportService
{
    public async Task<int> ImportAsync(
        string userId,
        Trading212StatementImportRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "UserId is required.",
                nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(request.SourceDocumentId) ||
            request.SourceDocumentId.Length > 128)
        {
            throw new ArgumentException(
                "sourceDocumentId must contain between 1 and 128 characters.",
                nameof(request));
        }

        var recordCount = Trading212StatementValidator.ValidateAndCount(request.Data);
        var records = Trading212StatementExtractor.Extract(request.Data);

        await persistence.SaveAsync(
            userId,
            request.SourceDocumentId,
            request.Data.GetRawText(),
            records,
            cancellationToken);
        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Imported Trading 212 statement {SourceDocumentId} for user {UserId}. Extracted {RecordCount} records.",
                request.SourceDocumentId,
                userId,
                recordCount);
        }
        
        return recordCount;
    }
}