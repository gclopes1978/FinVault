using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace Gclopes.FinVault.Identity.DependencyInjection;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddFinVaultRateLimiting(
    this IServiceCollection services,
    IHostEnvironment environment)
    {
        var isTesting = environment.IsEnvironment("Testing");

        ConfigureForwardedHeaders(services);
        ConfigureRateLimiter(services, isTesting);

        return services;
    }

    private static void ConfigureForwardedHeaders(IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            options.ForwardLimit = 1;
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();

            options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("10.0.0.0/8"));
            options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("172.16.0.0/12"));
            options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("192.168.0.0/16"));
        });
    }

    private static void ConfigureRateLimiter(
        IServiceCollection services,
        bool isTesting)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            ConfigureGlobalLimiter(options, isTesting);
            ConfigureAuthPolicies(options, isTesting);
        });
    }

    private static void ConfigureGlobalLimiter(
        RateLimiterOptions options,
        bool isTesting)
    {
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
            context => GetGlobalLimiterPartition(context, isTesting));
    }

    private static RateLimitPartition<string> GetGlobalLimiterPartition(
        HttpContext context,
        bool isTesting)
    {
        if (!isTesting && context.Request.Path.StartsWithSegments("/api/v1/auth/login"))
        {
            return RateLimitPartition.GetConcurrencyLimiter(
                "login-hash-slots",
                _ => new ConcurrencyLimiterOptions
                {
                    PermitLimit = 4,
                    QueueLimit = 8
                });
        }

        return RateLimitPartition.GetNoLimiter("none");
    }

    private static void ConfigureAuthPolicies(
        RateLimiterOptions options,
        bool isTesting)
    {
        options.AddPolicy(
            "AuthRegister",
            context => CreateRegisterPartition(context, isTesting));

        options.AddPolicy(
            "AuthLogin",
            context => CreateLoginPartition(context, isTesting));
    }

    private static RateLimitPartition<string> CreateRegisterPartition(
        HttpContext context,
        bool isTesting)
    {
        return CreateFixedWindowPartition(
            GetClientIp(context),
            permitLimit: isTesting ? 1000 : 3,
            window: isTesting
                ? TimeSpan.FromMinutes(1)
                : TimeSpan.FromMinutes(10));
    }

    private static RateLimitPartition<string> CreateLoginPartition(
        HttpContext context,
        bool isTesting)
    {
        return CreateFixedWindowPartition(
            GetClientIp(context),
            permitLimit: isTesting ? 1000 : 10,
            window: TimeSpan.FromMinutes(1));
    }

    private static RateLimitPartition<string> CreateFixedWindowPartition(
        string partitionKey,
        int permitLimit,
        TimeSpan window)
    {
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true
            });
    }

    private static string GetClientIp(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}