namespace Gclopes.FinVault.PensionPlans.Endpoints.DTO;

public sealed record PdfParserImportRequest<TData>(
    string? SourceDocumentId,
    TData? Data)
    where TData : class;
