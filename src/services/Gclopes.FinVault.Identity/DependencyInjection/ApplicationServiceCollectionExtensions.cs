using FluentValidation;
using Gclopes.FinVault.Identity.Application.Behaviors;
using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.DTOs;
using Gclopes.FinVault.Identity.Services.Implementations;
using Gclopes.FinVault.Identity.Services.Interfaces;
using MediatR;

namespace Gclopes.FinVault.Identity.DependencyInjection;

/// <summary>
/// Provides extension methods for registering application services.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Registers application services and dependencies.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddFinVaultApplication(
        this IServiceCollection services)
    {
        services.AddScoped<TokenService>();
        services.AddScoped<ClientSecretHasherService>();

        services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(Program).Assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddHttpContextAccessor();
        services.AddSingleton<ILoginAttemptStore, LoginAttemptStore>();
        services.AddHttpClient<ITurnstileVerifier, TurnstileVerifier>(c => c.Timeout = TimeSpan.FromSeconds(3));
        services.AddScoped<IPipelineBehavior<LoginUserCommand, AuthenticationResponse?>, LoginThrottlingBehavior>();

        services.AddControllers();

        return services;
    }
}