using System.Text.Json;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent.Tools;

/// <summary>
/// Lists the input documents using opaque ids, hiding file names and paths.
/// </summary>
public sealed class ListInputDocumentsTool(
    IInputDocumentDiscoveryService discoveryService,
    AgentRunContext runContext) : IAgentTool
{
    public string Name => "list_input_documents";

    public string Description =>
        "Lists the statement documents available for processing. Returns an opaque " +
        "document_id, the document type and the processing status of each one. " +
        "Call this first.";

    public JsonElement ParametersSchema => AgentJson.EmptySchema;

    public async Task<string> ExecuteAsync(
        JsonElement arguments,
        CancellationToken cancellationToken)
    {
        var documents = await discoveryService.DiscoverAsync(cancellationToken);
        runContext.Register(documents);

        return AgentJson.Serialize(runContext.GetStatuses());
    }
}
