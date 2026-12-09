using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Microsoft.Extensions.Logging;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

public sealed class SyntheticPortfolioOrchestratorService(
    IInputDocumentDiscoveryService documentDiscoveryService,
    IPdfExtractionService pdfExtractionService,
    IDemoPortfolioSeedService seedService,
    ILogger<SyntheticPortfolioOrchestratorService> logger)
    : ISyntheticPortfolioOrchestrator
{
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var documents = await documentDiscoveryService
            .DiscoverAsync(cancellationToken);
        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Document discovery completed. Found {DocumentCount} documents.",
                documents.Count);
        }

        if (documents.Count == 0)
        {
            logger.LogWarning(
                "No supported input documents were found; no demo records were seeded.");
        }

        var processedPdfCount = 0;
        var processedXtbCount = 0;
        var handledRecordCount = 0;

        foreach (var document in documents)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (document.DocumentType == InputDocumentType.Xtb)
            {
                handledRecordCount += await seedService.SeedXtbAsync(
                    document,
                    cancellationToken);
                processedXtbCount++;
                continue;
            }

            var extractionResult = await pdfExtractionService.ExtractAsync(
                document.FilePath,
                cancellationToken);
            ValidateDocumentType(document.DocumentType, extractionResult.DocumentType);

            handledRecordCount += await seedService.SeedPdfAsync(
                document,
                extractionResult.JsonData,
                cancellationToken);
            processedPdfCount++;
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Synthetic seed completed. Processed {PdfCount} PDF documents and " +
                "{XtbCount} XTB workbooks; {RecordCount} records were handled.",
            processedPdfCount,
            processedXtbCount,
            handledRecordCount);
        }
    }

    private static void ValidateDocumentType(
        InputDocumentType expectedDocumentType,
        string actualDocumentType)
    {
        var expectedType = expectedDocumentType switch
        {
            InputDocumentType.CurrentAccount => "bank_statement",
            InputDocumentType.PensionFund => "pension_fund",
            InputDocumentType.PensionInsurance => "pension_insurance",
            InputDocumentType.Trading212 => "trading212_statement",
            _ => throw new ArgumentOutOfRangeException(
                nameof(expectedDocumentType),
                expectedDocumentType,
                "The document category is not supported for PDF extraction.")
        };

        if (!string.Equals(
                expectedType,
                actualDocumentType,
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"PDF document type mismatch. Expected '{expectedType}', but received '{actualDocumentType}'.");
        }
    }
}