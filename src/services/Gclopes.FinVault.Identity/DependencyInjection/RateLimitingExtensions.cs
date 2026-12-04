using System.Threading.RateLimiting;

namespace Gclopes.FinVault.Identity.DependencyInjection;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddFinVaultRateLimiting(
        this IServiceCollection services,
        IHostEnvironment environment)
    {
        var isTesting = environment.IsEnvironment("Testing");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy("AuthRegister", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIp(context),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = isTesting ? 1000 : 3,
                        Window = isTesting
                            ? TimeSpan.FromMinutes(1)
                            : TimeSpan.FromMinutes(10),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            options.AddPolicy("AuthLogin", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIp(context),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = isTesting ? 1000 : 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }

    private static string GetClientIp(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}