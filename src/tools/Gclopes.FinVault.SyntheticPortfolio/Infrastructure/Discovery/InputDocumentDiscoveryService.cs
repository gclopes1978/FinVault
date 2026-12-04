using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Discovery;

public sealed class InputDocumentDiscoveryService(
    IOptions<SyntheticPortfolioOptions> options)
    : IInputDocumentDiscoveryService
{
    private readonly SyntheticPortfolioOptions _options = options.Value;
    private const string PdfPattern = ".pdf";
    private const string ExcelPattern = ".xlsx";
    public Task<IReadOnlyList<InputDocument>> DiscoverAsync(
        CancellationToken cancellationToken = default)
    {
        var inputDirectory = Path.GetFullPath(_options.InputDirectory);

        if (!Directory.Exists(inputDirectory))
        {
            throw new DirectoryNotFoundException(
                "The configured input directory does not exist.");
        }

        var documents = new List<InputDocument>();
        DiscoverDocuments(
            inputDirectory,
            "current-account",
            PdfPattern,
            InputDocumentType.CurrentAccount,
            documents,
            cancellationToken);

        DiscoverDocuments(
            inputDirectory,
            "pension-fund",
            PdfPattern,
            InputDocumentType.PensionFund,
            documents,
            cancellationToken);

        DiscoverDocuments(
            inputDirectory,
            "pension-insurance",
            PdfPattern,
            InputDocumentType.PensionInsurance,
            documents,
            cancellationToken);

        DiscoverDocuments(
            inputDirectory,
            "trading212",
            PdfPattern,
            InputDocumentType.Trading212,
            documents,
            cancellationToken);

        DiscoverDocuments(
            inputDirectory,
            "xtb",
            ExcelPattern,
            InputDocumentType.Xtb,
            documents,
            cancellationToken);

        return Task.FromResult<IReadOnlyList<InputDocument>>(
            documents.AsReadOnly());
    }

    private static void DiscoverDocuments(
    string inputDirectory,
    string category,
    string extension,
    InputDocumentType documentType,
    List<InputDocument> documents,
    CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var categoryDirectory = Path.GetFullPath(
            Path.Combine(inputDirectory, category));

        if (!Directory.Exists(categoryDirectory))
            return;

        foreach (var filePath in Directory.EnumerateFiles(
                     categoryDirectory,
                     "*",
                     SearchOption.TopDirectoryOnly))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!string.Equals(
                    Path.GetExtension(filePath),
                    extension,
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var absolutePath = Path.GetFullPath(filePath);

            documents.Add(new InputDocument(
                absolutePath,
                Path.GetFileName(absolutePath),
                documentType));
        }
    }
}