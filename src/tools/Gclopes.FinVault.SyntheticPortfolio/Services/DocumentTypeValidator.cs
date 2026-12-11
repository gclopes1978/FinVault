using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

/// <summary>
/// Validates that the document type detected by the extractor matches the
/// type inferred from the input folder. Shared by the classic orchestrator
/// and the agent tools.
/// </summary>
public static class DocumentTypeValidator
{
    public static void Validate(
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

        if (!string.Equals(expectedType, actualDocumentType, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"PDF document type mismatch. Expected '{expectedType}', but received '{actualDocumentType}'.");
        }
    }
}
