using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Models.Agent;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Ollama;

/// <summary>
/// Provides HTTP communication with a local Ollama instance.
/// </summary>
public sealed class OllamaClient(
    HttpClient httpClient,
    IOptions<SyntheticPortfolioOptions> options) : IOllamaClient
{
    // No naming policy: property names (e.g. keep_alive) are sent as written.
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly SyntheticPortfolioOptions _options = options.Value;

    /// <inheritdoc />
    public async Task<string> GenerateJsonAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);
        ArgumentException.ThrowIfNullOrWhiteSpace(userPrompt);

        var request = new
        {
            model = _options.OllamaModel,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            format = "json",
            stream = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "api/chat",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var responseStream =
            await response.Content.ReadAsStreamAsync(cancellationToken);

        using var document = await JsonDocument.ParseAsync(
            responseStream,
            cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("message", out var message) ||
            !message.TryGetProperty("content", out var content))
        {
            throw new InvalidOperationException(
                "Ollama returned an invalid response.");
        }

        var result = content.GetString();

        if (string.IsNullOrWhiteSpace(result))
        {
            throw new InvalidOperationException(
                "Ollama returned an empty response.");
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<OllamaChatMessage> ChatAsync(
        IReadOnlyList<OllamaChatMessage> messages,
        IReadOnlyList<OllamaToolDefinition> tools,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(messages);
        ArgumentNullException.ThrowIfNull(tools);

        var request = new
        {
            model = _options.OllamaModel,
            messages,
            tools,
            stream = false,
            // Qwen3 would otherwise emit a long reasoning block before each answer.
            think = false,
            keep_alive = _options.OllamaKeepAlive,
            options = new
            {
                num_ctx = _options.OllamaNumCtx,
                temperature = _options.OllamaTemperature
            }
        };

        using var response = await httpClient.PostAsJsonAsync(
            "api/chat",
            request,
            SerializerOptions,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Ollama returned {(int)response.StatusCode}: {body}",
                inner: null,
                response.StatusCode);
        }

        var chatResponse = await response.Content
            .ReadFromJsonAsync<OllamaChatResponse>(SerializerOptions, cancellationToken);

        return chatResponse?.Message
            ?? throw new InvalidOperationException("Ollama returned an invalid response.");
    }
}
