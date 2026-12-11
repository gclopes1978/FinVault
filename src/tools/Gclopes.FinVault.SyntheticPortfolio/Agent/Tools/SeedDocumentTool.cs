using System.Text.Json;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent.Tools;

/// <summary>
/// Seeds the demo database with the synthetic data of one extracted document.
/// </summary>
public sealed class SeedDocumentTool(
    IDemoPortfolioSeedService seedService,
    AgentRunContext runContext) : IAgentTool
{
    public string Name => "seed_document";

    public string Description =>
        "Writes the synthetic demo data of one document to the database. PDF documents " +
        "must be extracted first with extract_document. Safe to call again for the same document.";

    public JsonElement ParametersSchema => AgentJson.DocumentIdSchema;

    public async Task<string> ExecuteAsync(
        JsonElement arguments,
        CancellationToken cancellationToken)
    {
        var documentId = ToolArguments.GetRequiredString(arguments, "document_id");
        var document = runContext.GetDocument(documentId);

        if (runContext.IsSeeded(documentId))
        {
            return AgentJson.Serialize(new { status = "already_seeded" });
        }

        int handledRecords;

        if (document.DocumentType == InputDocumentType.Xtb)
        {
            handledRecords = await seedService.SeedXtbAsync(document, cancellationToken);
        }
        else
        {
            var extractedDataJson = runContext.GetExtraction(documentId)
                ?? throw new ToolExecutionException(
                    "Document not extracted yet. Call extract_document first.");

            handledRecords = await seedService.SeedPdfAsync(
                document,
                extractedDataJson,
                cancellationToken);
        }

        runContext.MarkSeeded(documentId, handledRecords);

        return AgentJson.Serialize(new
        {
            status = "seeded",
            records_handled = handledRecords
        });
    }
}
