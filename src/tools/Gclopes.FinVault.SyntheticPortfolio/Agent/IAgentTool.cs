using System.Text.Json;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// A capability the LLM agent can invoke. Tools execute deterministic code
/// and return a short, non-sensitive text result to the model.
/// </summary>
public interface IAgentTool
{
    /// <summary>
    /// Unique snake_case name the model uses to call the tool.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Explains to the model what the tool does and when to use it.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// JSON Schema describing the tool arguments.
    /// </summary>
    JsonElement ParametersSchema { get; }

    /// <summary>
    /// Executes the tool. The returned text is sent back to the model.
    /// </summary>
    Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken);
}
