using Gclopes.FinVault.Identity.DependencyInjection;

namespace Gclopes.FinVault.Identity;

/// <summary>
/// Main entry point for the Identity Microservice.
/// </summary>
public partial class Program
{
    protected Program()
    {
    }

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddEndpointsApiExplorer()
            .AddSwaggerGen()
            .AddFinVaultPersistence(builder.Configuration)
            .AddFinVaultIdentity()
            .AddFinVaultAuthentication(builder.Configuration)
            .AddFinVaultApplication()
            .AddFinVaultRateLimiting(builder.Environment);

        var app = builder.Build();
        if (app.Environment.IsProduction() && string.IsNullOrWhiteSpace(app.Configuration["Turnstile:SecretKey"]))
            throw new InvalidOperationException("Turnstile:SecretKey is required in Production.");
        app.UseFinVaultPipeline();

        app.Run();
    }
}