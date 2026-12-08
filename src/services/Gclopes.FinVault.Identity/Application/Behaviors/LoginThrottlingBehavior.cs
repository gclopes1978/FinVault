using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.DTOs;
using Gclopes.FinVault.Identity.Application.Exceptions;
using Gclopes.FinVault.Identity.Services;
using Gclopes.FinVault.Identity.Services.Interfaces;
using MediatR;
using System.Diagnostics;

namespace Gclopes.FinVault.Identity.Application.Behaviors;

public sealed class LoginThrottlingBehavior(
    ILoginAttemptStore store,
    ITurnstileVerifier turnstile,
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration)
    : IPipelineBehavior<LoginUserCommand, AuthenticationResponse?>
{
    public async Task<AuthenticationResponse?> Handle(
        LoginUserCommand request,
        RequestHandlerDelegate<AuthenticationResponse?> next,
        CancellationToken cancellationToken)
    {
        var globalThreshold = configuration.GetValue("Login:GlobalFailuresPerMinuteForCaptcha", 100);
        var emailThreshold = configuration.GetValue("Login:EmailFailuresForCaptcha", 3);

        var captchaRequired = turnstile.IsEnabled &&
            (store.GetGlobalFailures() >= globalThreshold ||
             store.GetFailures(request.Email) >= emailThreshold);

        if (captchaRequired)
        {
            var ip = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

            // Cheap check BEFORE the Argon2 hash runs
            if (!await turnstile.VerifyAsync(request.CaptchaToken, ip, cancellationToken))
                throw new CaptchaRequiredException();
        }

        var started = Stopwatch.GetTimestamp();
        var result = await next(cancellationToken);

        if (result is not null)
        {
            store.Reset(request.Email);
            return result;
        }

        store.RegisterFailure(request.Email);

        // Equalise failure latency so "unknown email" and "wrong password" cannot be told apart by timing
        var floor = TimeSpan.FromMilliseconds(configuration.GetValue("Login:MinFailureDelayMs", 400));
        var remaining = floor - Stopwatch.GetElapsedTime(started);
        if (remaining > TimeSpan.Zero)
            await Task.Delay(remaining, cancellationToken);

        return null;
    }
}