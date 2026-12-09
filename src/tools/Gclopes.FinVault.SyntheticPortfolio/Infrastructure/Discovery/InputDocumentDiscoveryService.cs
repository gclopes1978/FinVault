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
        cancellationToken.ThrowIfCancellationRequested();

        var inputDirectory = PathResolver.ResolveExistingDirectory(
            _options.InputDirectory);

        var documents = new List<InputDocument>();
        var categories = new Dictionary<string, (InputDocumentType Type, string Extension)>(
            StringComparer.Ordinal)
        {
            ["currentaccount"] = (InputDocumentType.CurrentAccount, PdfPattern),
            ["pensionfund"] = (InputDocumentType.PensionFund, PdfPattern),
            ["fundoppr"] = (InputDocumentType.PensionFund, PdfPattern),
            ["pensioninsurance"] = (InputDocumentType.PensionInsurance, PdfPattern),
            ["seguroppr"] = (InputDocumentType.PensionInsurance, PdfPattern),
            ["trading212"] = (InputDocumentType.Trading212, PdfPattern),
            ["xtb"] = (InputDocumentType.Xtb, ExcelPattern)
        };

        foreach (var categoryDirectory in Directory.EnumerateDirectories(inputDirectory))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var categoryName = NormalizeCategory(Path.GetFileName(categoryDirectory));
            if (!categories.TryGetValue(categoryName, out var category))
            {
                continue;
            }

            DiscoverDocuments(
                categoryDirectory,
                category.Extension,
                category.Type,
                documents,
                cancellationToken);
        }

        return Task.FromResult<IReadOnlyList<InputDocument>>(
            documents
                .OrderBy(document => document.FilePath, StringComparer.OrdinalIgnoreCase)
                .ToList()
                .AsReadOnly());
    }

    private static void DiscoverDocuments(
        string categoryDirectory,
        string extension,
        InputDocumentType documentType,
        List<InputDocument> documents,
        CancellationToken cancellationToken)
    {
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

    private static string NormalizeCategory(string category) =>
        new([.. category
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)]);
}