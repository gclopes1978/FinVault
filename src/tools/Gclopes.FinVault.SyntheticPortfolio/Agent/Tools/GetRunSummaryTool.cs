using System.Text.Json;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent.Tools;

/// <summary>
/// Reports how many documents are done and which ones are still pending.
/// </summary>
public sealed class GetRunSummaryTool(AgentRunContext runContext) : IAgentTool
{
    public string Name => "get_run_summary";

    public string Description =>
        "Returns the total number of documents, how many were seeded and the ids still " +
        "pending. Call it once at the end to verify that nothing was missed.";

    public JsonElement ParametersSchema => AgentJson.EmptySchema;

    public Task<string> ExecuteAsync(
        JsonElement arguments,
        CancellationToken cancellationToken)
    {
        var pending = runContext.PendingDocumentIds;

        var summary = AgentJson.Serialize(new
        {
            total = runContext.DocumentCount,
            seeded = runContext.DocumentCount - pending.Count,
            pending,
            records_handled = runContext.HandledRecordCount
        });

        return Task.FromResult(summary);
    }
}
