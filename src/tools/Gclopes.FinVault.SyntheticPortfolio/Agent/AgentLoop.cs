using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Models.Agent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Outcome of an agent run. <see cref="Completed"/> only means the model
/// stopped calling tools; success is verified against the run context.
/// </summary>
public sealed record AgentRunResult(bool Completed, int Iterations, string FinalMessage);

public interface IAgentLoop
{
    Task<AgentRunResult> RunAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken);
}

/// <summary>
/// Runs the tool-calling loop: ask the model, execute the requested tools,
/// feed the results back, and repeat until the model answers without tools.
/// </summary>
public sealed class AgentLoop(
    IOllamaClient ollamaClient,
    AgentToolRegistry toolRegistry,
    IOptions<SyntheticPortfolioOptions> options,
    ILogger<AgentLoop> logger) : IAgentLoop
{
    private const int MaxToolResultChars = 2000;

    public async Task<AgentRunResult> RunAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);
        ArgumentException.ThrowIfNullOrWhiteSpace(userPrompt);

        var maxIterations = options.Value.AgentMaxIterations;
        var toolDefinitions = toolRegistry.GetDefinitions();
        var messages = new List<OllamaChatMessage>
        {
            OllamaChatMessage.System(systemPrompt),
            OllamaChatMessage.User(userPrompt)
        };

        for (var iteration = 1; iteration <= maxIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var reply = await ollamaClient.ChatAsync(
                messages,
                toolDefinitions,
                cancellationToken);

            messages.Add(reply);

            if (reply.ToolCalls is not { Count: > 0 } toolCalls)
            {
                if(logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation(
                        "Agent finished after {Iterations} iteration(s). Final message: {Message}",
                        iteration,
                        reply.Content);
                }

                return new AgentRunResult(true, iteration, reply.Content);
            }

            foreach (var toolCall in toolCalls)
            {
                var result = await ExecuteToolAsync(toolCall, cancellationToken);
                messages.Add(OllamaChatMessage.Tool(toolCall.Function.Name, result));
            }
        }

        logger.LogWarning(
            "Agent stopped after reaching the limit of {MaxIterations} iterations.",
            maxIterations);

        return new AgentRunResult(false, maxIterations, string.Empty);
    }

    private async Task<string> ExecuteToolAsync(
        OllamaToolCall toolCall,
        CancellationToken cancellationToken)
    {
        var toolName = toolCall.Function.Name;
        var arguments = toolCall.Function.Arguments ?? default;
        var rawArguments = arguments.ValueKind == System.Text.Json.JsonValueKind.Undefined
            ? "{}"
            : arguments.GetRawText();

        if(logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Agent tool call: {Tool} {Arguments}",
                toolName,
                rawArguments);
        }

        if (!toolRegistry.TryGet(toolName, out var tool))
        {
            var available = string.Join(", ", toolRegistry.Names);
            return $"ERROR: unknown tool '{toolName}'. Available tools: {available}.";
        }

        string result;

        try
        {
            result = await tool.ExecuteAsync(arguments, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (ToolExecutionException exception)
        {
            logger.LogWarning(
                exception,
                "Tool {Tool} failed",
                toolName);

            return $"ERROR: {exception.Message}";
        }
        catch (Exception exception)
        {
            // Unexpected errors may contain paths or data, so only the logs get the details.
            logger.LogError(exception, "Tool {Tool} failed unexpectedly.", toolName);
            return "ERROR: the tool failed unexpectedly. Do not repeat the same call; " +
                   "continue with the other documents.";
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Agent tool result: {Tool} {Result}", toolName, result);
        }

        return result.Length <= MaxToolResultChars
            ? result
            : result[..MaxToolResultChars] + "...(truncated)";
    }
}
