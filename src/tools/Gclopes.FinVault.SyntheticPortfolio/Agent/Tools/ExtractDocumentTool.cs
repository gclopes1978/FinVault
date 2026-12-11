using System.Text.Json;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Gclopes.FinVault.SyntheticPortfolio.Services;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent.Tools;

/// <summary>
/// Extracts structured data from a document. The data is kept in the run
/// context and is never returned to the model.
/// </summary>
public sealed class ExtractDocumentTool(
    IPdfExtractionService pdfExtractionService,
    AgentRunContext runContext) : IAgentTool
{
    public string Name => "extract_document";

    public string Description =>
        "Extracts the data of one document so it can be seeded. Requires a document_id " +
        "from list_input_documents. Returns only a status, never the extracted data.";

    public JsonElement ParametersSchema => AgentJson.DocumentIdSchema;

    public async Task<string> ExecuteAsync(
        JsonElement arguments,
        CancellationToken cancellationToken)
    {
        var documentId = ToolArguments.GetRequiredString(arguments, "document_id");
        var document = runContext.GetDocument(documentId);

        if (document.DocumentType == InputDocumentType.Xtb)
        {
            runContext.StoreExtraction(documentId, null);

            return AgentJson.Serialize(new
            {
                status = "extracted",
                note = "XTB workbooks need no separate extraction."
            });
        }

        var result = await pdfExtractionService.ExtractAsync(
            document.FilePath,
            cancellationToken);

        try
        {
            DocumentTypeValidator.Validate(document.DocumentType, result.DocumentType);
        }
        catch (InvalidOperationException exception)
        {
            throw new ToolExecutionException(exception.Message);
        }

        runContext.StoreExtraction(documentId, result.JsonData);

        return AgentJson.Serialize(new
        {
            status = "extracted",
            detected_type = result.DocumentType
        });
    }
}
