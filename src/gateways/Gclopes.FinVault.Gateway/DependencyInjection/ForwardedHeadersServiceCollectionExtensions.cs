using Microsoft.AspNetCore.HttpOverrides;

namespace Gclopes.FinVault.Gateway.DependencyInjection;

public static class ForwardedHeadersServiceCollectionExtensions
{
    public static IServiceCollection AddGatewayForwardedHeaders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection("ForwardedHeaders");
        var trustedNetworks = section.GetSection("TrustedNetworks").Get<string[]>() ?? [];

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            options.ForwardLimit = section.GetValue("ForwardLimit", 1);

            // Drop the default loopback trust; only explicitly configured networks are trusted
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();

            foreach (var network in trustedNetworks)
                options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
        });

        return services;
    }
}