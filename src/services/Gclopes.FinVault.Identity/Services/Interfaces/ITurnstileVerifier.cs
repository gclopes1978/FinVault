namespace Gclopes.FinVault.Identity.Services.Interfaces
{
    public interface ITurnstileVerifier
    {
        bool IsEnabled { get; }
        Task<bool> VerifyAsync(string? token, string? ip, CancellationToken ct);
    }
}
