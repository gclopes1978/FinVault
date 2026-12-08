using Gclopes.FinVault.Identity.Services.Interfaces;
using System.Text.Json.Serialization;

namespace Gclopes.FinVault.Identity.Services.Implementations;

public sealed class TurnstileVerifier(
    HttpClient http,
    IConfiguration config,
    ILogger<TurnstileVerifier> logger) : ITurnstileVerifier
{
    private readonly string? _secret = config["Turnstile:SecretKey"];

    private readonly string _siteVerifyUrl =
        config["Turnstile:SiteVerifyUrl"]
        ?? throw new InvalidOperationException(
            "Turnstile:SiteVerifyUrl configuration is missing.");

    public bool IsEnabled => !string.IsNullOrWhiteSpace(_secret);

    public async Task<bool> VerifyAsync(
        string? token,
        string? ip,
        CancellationToken ct)
    {
        if (!IsEnabled || string.IsNullOrWhiteSpace(token) || token.Length > 2048)
            return false;

        try
        {
            var form = new Dictionary<string, string>
            {
                ["secret"] = _secret!,
                ["response"] = token
            };

            if (ip is not null)
                form["remoteip"] = ip;

            using var response = await http.PostAsync(
                _siteVerifyUrl,
                new FormUrlEncodedContent(form),
                ct);

            if (!response.IsSuccessStatusCode)
                return false;

            var body = await response.Content.ReadFromJsonAsync<TurnstileResponse>(ct);

            return body?.Success == true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Fail closed: if Cloudflare is unreachable the login is refused.
            logger.LogWarning(ex, "Turnstile verification failed.");
            return false;
        }
    }

    private sealed record TurnstileResponse(
        [property: JsonPropertyName("success")] bool Success);
}