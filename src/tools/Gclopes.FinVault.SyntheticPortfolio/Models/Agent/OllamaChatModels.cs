using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gclopes.FinVault.SyntheticPortfolio.Models.Agent;

/// <summary>
/// A single message of an Ollama /api/chat conversation.
/// </summary>
public sealed record OllamaChatMessage
{
    [JsonPropertyName("role")]
    public required string Role { get; init; }

    [JsonPropertyName("content")]
    public string Content { get; init; } = string.Empty;

    /// <summary>
    /// Tool calls requested by the assistant (assistant messages only).
    /// </summary>
    [JsonPropertyName("tool_calls")]
    public IReadOnlyList<OllamaToolCall>? ToolCalls { get; init; }

    /// <summary>
    /// Name of the tool that produced this message (tool messages only).
    /// </summary>
    [JsonPropertyName("tool_name")]
    public string? ToolName { get; init; }

    public static OllamaChatMessage System(string content) =>
        new() { Role = "system", Content = content };

    public static OllamaChatMessage User(string content) =>
        new() { Role = "user", Content = content };

    public static OllamaChatMessage Tool(string toolName, string content) =>
        new() { Role = "tool", ToolName = toolName, Content = content };
}

public sealed record OllamaToolCall
{
    [JsonPropertyName("function")]
    public required OllamaToolCallFunction Function { get; init; }
}

public sealed record OllamaToolCallFunction
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Arguments as a JSON object. Null when the model sent none.
    /// </summary>
    [JsonPropertyName("arguments")]
    public JsonElement? Arguments { get; init; }
}

public sealed record OllamaToolDefinition(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("function")] OllamaFunctionDefinition Function);

public sealed record OllamaFunctionDefinition(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("parameters")] JsonElement Parameters);

public sealed record OllamaChatResponse(
    [property: JsonPropertyName("message")] OllamaChatMessage? Message);
