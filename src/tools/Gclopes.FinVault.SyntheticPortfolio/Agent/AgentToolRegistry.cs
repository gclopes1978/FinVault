using System.Diagnostics.CodeAnalysis;
using Gclopes.FinVault.SyntheticPortfolio.Models.Agent;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Holds the tools available to the agent and exposes them to the model.
/// </summary>
public sealed class AgentToolRegistry
{
    private readonly Dictionary<string, IAgentTool> _tools;

    public AgentToolRegistry(IEnumerable<IAgentTool> tools)
    {
        ArgumentNullException.ThrowIfNull(tools);
        _tools = tools.ToDictionary(tool => tool.Name, StringComparer.Ordinal);
    }

    public IReadOnlyCollection<string> Names => _tools.Keys;

    public bool TryGet(string name, [NotNullWhen(true)] out IAgentTool? tool) =>
        _tools.TryGetValue(name, out tool);

    public IReadOnlyList<OllamaToolDefinition> GetDefinitions() =>
        _tools.Values
            .Select(tool => new OllamaToolDefinition(
                "function",
                new OllamaFunctionDefinition(
                    tool.Name,
                    tool.Description,
                    tool.ParametersSchema)))
            .ToList();
}
