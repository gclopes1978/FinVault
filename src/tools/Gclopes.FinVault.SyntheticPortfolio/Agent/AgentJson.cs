using System.Text.Json;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Shared JSON helpers for agent tools.
/// </summary>
public static class AgentJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Schema for tools that take no arguments.
    /// </summary>
    public static JsonElement EmptySchema { get; } = ParseSchema(
        """{ "type": "object", "properties": {}, "required": [] }""");

    /// <summary>
    /// Schema for tools that take a single document id.
    /// </summary>
    public static JsonElement DocumentIdSchema { get; } = ParseSchema(
        """
        {
          "type": "object",
          "properties": {
            "document_id": {
              "type": "string",
              "description": "Id returned by list_input_documents, for example doc-1."
            }
          },
          "required": ["document_id"]
        }
        """);

    public static JsonElement ParseSchema(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);
}

/// <summary>
/// Helpers to read tool arguments sent by the model, which are untrusted input.
/// </summary>
public static class ToolArguments
{
    public static string GetRequiredString(JsonElement arguments, string name)
    {
        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(name, out var property) ||
            property.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(property.GetString()))
        {
            throw new ToolExecutionException(
                $"Missing or invalid required string argument '{name}'.");
        }

        return property.GetString()!;
    }
}
