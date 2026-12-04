namespace Gclopes.FinVault.SyntheticPortfolio.Models;

public enum InputDocumentType
{
    CurrentAccount,
    PensionFund,
    PensionInsurance,
    Trading212,
    Xtb
}

public sealed record InputDocument(
    string FilePath,
    string FileName,
    InputDocumentType DocumentType);