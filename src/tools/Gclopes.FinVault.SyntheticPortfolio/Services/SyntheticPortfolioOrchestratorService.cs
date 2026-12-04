using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Xtb;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;
using Microsoft.Extensions.Logging;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

public sealed class SyntheticPortfolioOrchestratorService(
    IInputDocumentDiscoveryService documentDiscoveryService,
    IPdfExtractionService pdfExtractionService,
    IXtbExcelExtractionService xtbExcelExtractionService,
    ILogger<SyntheticPortfolioOrchestratorService> logger)
    : ISyntheticPortfolioOrchestrator
{
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("SyntheticPortfolio orchestration started.");
        }

        var documents = await documentDiscoveryService
            .DiscoverAsync(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Document discovery completed. Found {DocumentCount} documents.",
                documents.Count);
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            documents
                .GroupBy(document => document.DocumentType)
                .Select(group => new
                {
                    DocumentType = group.Key,
                    Count = group.Count()
                })
                .ToList()
                .ForEach(documentCount =>
                    logger.LogInformation(
                        "Found {DocumentCount} documents of type {DocumentType}.",
                        documentCount.Count,
                        documentCount.DocumentType));
        }

        var pdfDocuments = documents.Where(
            document => document.DocumentType != InputDocumentType.Xtb);

        var extractedDocumentCount = 0;

        foreach (var document in pdfDocuments)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var extractionResult = await pdfExtractionService.ExtractAsync(
                document.FilePath,
                cancellationToken);

            ValidateDocumentType(document.DocumentType, extractionResult.DocumentType);

            // Não registar o conteúdo extraído: pode conter dados financeiros pessoais.
            extractedDocumentCount++;
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "PDF extraction completed. Processed {DocumentCount} documents.",
                extractedDocumentCount);
        }

        var xtbDocuments = documents.Where(
            document => document.DocumentType == InputDocumentType.Xtb);

        var xtbSyntheticProfiles = new List<XtbSyntheticProfile>();

        foreach (var document in xtbDocuments)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var extractionResult = await xtbExcelExtractionService.ExtractAsync(
                document.FilePath,
                cancellationToken);

            var syntheticProfile = XtbSyntheticProfileMapper.Map(extractionResult);

            xtbSyntheticProfiles.Add(syntheticProfile);
        }

        var totalClosedPositions = xtbSyntheticProfiles.Sum(
            profile => profile.TotalClosedPositions);

        var totalOpenPositions = xtbSyntheticProfiles.Sum(
            profile => profile.TotalOpenPositions);

        var totalCashOperations = xtbSyntheticProfiles.Sum(
            profile => profile.TotalCashOperations);

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "XTB extraction completed. Processed {DocumentCount} workbooks, " +
                "with {ClosedPositionsCount} closed positions, " +
                "{OpenPositionsCount} open positions and " +
                "{CashOperationsCount} cash operations.",
                xtbSyntheticProfiles.Count,
                totalClosedPositions,
                totalOpenPositions,
                totalCashOperations);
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