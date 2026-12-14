using System.Text.Json;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Runs the LLM agent and, when it does not manage to process every document,
/// falls back to the deterministic orchestrator (which is idempotent).
/// </summary>
public sealed class AgentPortfolioOrchestrator(
    IAgentLoop agentLoop,
    AgentRunContext runContext,
    SyntheticPortfolioOrchestratorService fallbackOrchestrator,
    IOptions<SyntheticPortfolioOptions> options,
    ILogger<AgentPortfolioOrchestrator> logger) : ISyntheticPortfolioOrchestrator
{
    private const string SystemPrompt =
        """
        You are an orchestration agent that seeds demo data from statement documents.
        You can only act through tools. You never see file names, paths or financial values.

        Workflow:
        1. Call list_input_documents once.
        2. For each document, call extract_document and then seed_document, using its document_id.
        3. If a tool returns an ERROR, do not repeat the same call more than once.
           Skip that document and continue with the next one.
        4. When every document was handled, call get_run_summary once,
           then reply with a short plain-text summary.

        Only use document ids returned by list_input_documents. Never invent ids.
        """;

    private const string UserPrompt = "Process every input document now.";

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(TimeSpan.FromSeconds(options.Value.AgentTimeoutSeconds));

        try
        {
            var result = await agentLoop.RunAsync(
                SystemPrompt,
                UserPrompt,
                timeoutSource.Token);
            if(logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation(
                    "Agent run ended. Completed: {Completed}; iterations: {Iterations}. Final message: {Message}",
                    result.Completed,
                    result.Iterations,
                    result.FinalMessage);
            }
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "Agent run timed out.");
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or InvalidOperationException)
        {
            logger.LogError(exception, "Agent run failed.");
        }

        // Verify against real state: never trust the model's own claim of success.
        var pendingCount = runContext.PendingDocumentIds.Count;

        if (runContext.DocumentCount > 0 && pendingCount == 0)
        {
            if(logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation(
                    "Agent seeded all {Count} documents ({Records} records).",
                    runContext.DocumentCount,
                    runContext.HandledRecordCount);
            }

            return;
        }

        logger.LogWarning(
            "Agent left {Pending} of {Total} documents unprocessed. " +
            "Falling back to the deterministic orchestrator.",
            pendingCount,
            runContext.DocumentCount);

        await fallbackOrchestrator.ExecuteAsync(cancellationToken);
    }
}
