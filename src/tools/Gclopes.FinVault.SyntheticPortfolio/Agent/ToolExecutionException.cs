namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Thrown by a tool for expected failures. The message is safe to show to the
/// model, so it must never contain paths, file names or financial values.
/// </summary>
public sealed class ToolExecutionException(string message) : Exception(message);
