using Gclopes.FinVault.SyntheticPortfolio.Models.Agent;

namespace Gclopes.FinVault.SyntheticPortfolio.Abstractions;

/// <summary>
/// Defines the contract for interacting with a local Ollama model.
/// </summary>
public interface IOllamaClient
{
    /// <summary>
    /// Generates a structured response from the configured model.
    /// </summary>
    Task<string> GenerateJsonAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a conversation plus tool definitions and returns the assistant
    /// reply, which may contain tool calls instead of text.
    /// </summary>
    Task<OllamaChatMessage> ChatAsync(
        IReadOnlyList<OllamaChatMessage> messages,
        IReadOnlyList<OllamaToolDefinition> tools,
        CancellationToken cancellationToken = default);
}
