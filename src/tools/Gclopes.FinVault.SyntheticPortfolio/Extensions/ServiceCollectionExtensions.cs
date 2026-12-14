using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Agent;
using Gclopes.FinVault.SyntheticPortfolio.Agent.Tools;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Services.Implementations;
using Gclopes.FinVault.Investments.Services.Implementations.Trading212;
using Gclopes.FinVault.Investments.Services.Interfaces;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Discovery;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Hosting;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Ollama;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.PdfExtraction;
using Gclopes.FinVault.SyntheticPortfolio.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using CurrentAccountDbContext = Gclopes.FinVault.CurrentAccount.Data.CurrentAccountDbContext;
using PensionPlansDbContext = Gclopes.FinVault.PensionPlans.Data.PensionPlansDbContext;

namespace Gclopes.FinVault.SyntheticPortfolio.Extensions;

/// <summary>
/// Provides dependency injection extensions for the synthetic portfolio application.
/// </summary>
public static class ServiceCollectionExtensions
{
    private const char UriPathSeparator = '/';

    /// <summary>
    /// Registers synthetic portfolio configuration.
    /// </summary>
    public static IServiceCollection AddSyntheticPortfolioConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<SyntheticPortfolioOptions>()
            .Bind(configuration.GetSection(SyntheticPortfolioOptions.SectionName))
            .Validate(
                options => Uri.TryCreate(
                    options.OllamaBaseUrl,
                    UriKind.Absolute,
                    out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp ||
                     uri.Scheme == Uri.UriSchemeHttps),
                "OllamaBaseUrl must be a valid HTTP or HTTPS URL.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.OllamaModel),
                "OllamaModel is required.")
            .Validate(
                options => options.HistoryMonths > 0,
                "HistoryMonths must be greater than zero.")
            .Validate(
                options => options.MaxPdfSizeBytes > 0,
                "MaxPdfSizeBytes must be greater than zero.")
            .Validate(
                options => options.PdfExtractionTimeoutSeconds > 0,
                "PdfExtractionTimeoutSeconds must be greater than zero.")
            .Validate(
                options => options.AgentMaxIterations is > 0 and <= 50,
                "AgentMaxIterations must be between 1 and 50.")
            .Validate(
                options => options.AgentTimeoutSeconds > 0 &&
                    options.OllamaTimeoutSeconds > 0,
                "AgentTimeoutSeconds and OllamaTimeoutSeconds must be greater than zero.")
            .Validate(
                options => options.OllamaNumCtx >= 2048,
                "OllamaNumCtx must be at least 2048.")
            .Validate(
                options => options.SeedEnabled,
                "SyntheticPortfolio:SeedEnabled must be true to write demo data.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.DemoUserId) &&
                    options.DemoUserId.Length <= 450,
                "SyntheticPortfolio:DemoUserId must contain between 1 and 450 characters.")
            .ValidateOnStart();

        return services;
    }

    /// <summary>
    /// Registers infrastructure services.
    /// </summary>
    public static IServiceCollection AddSyntheticPortfolioInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var defaultConnection = configuration.GetConnectionString("DefaultConnection");
        var currentAccountConnection = GetConnectionString(
            configuration,
            "CurrentAccount",
            defaultConnection);
        var pensionPlansConnection = GetConnectionString(
            configuration,
            "PensionPlans",
            defaultConnection);
        var investmentsConnection = GetConnectionString(
            configuration,
            "Investments",
            defaultConnection);

        services.AddDbContext<CurrentAccountDbContext>(options =>
            options.UseSqlServer(currentAccountConnection));
        services.AddDbContext<PensionPlansDbContext>(options =>
            options.UseSqlServer(pensionPlansConnection));
        services.AddDbContext<InvestmentsDbContext>(options =>
            options.UseSqlServer(investmentsConnection));

        services.AddScoped<IXtbExcelImporter, XtbExcelImporter>();
        services.AddScoped<Trading212StatementPersistence>();
        services.AddSingleton<IPdfExtractionService, PythonPdfExtractionService>();
        services.AddSingleton<IInputDocumentDiscoveryService, InputDocumentDiscoveryService>();
        services.AddScoped<IDemoPortfolioSeedService, DemoPortfolioSeedService>();

        services.AddHttpClient<IOllamaClient, OllamaClient>((serviceProvider, client) =>
        {
            var portfolioOptions = serviceProvider
                .GetRequiredService<IOptions<SyntheticPortfolioOptions>>().Value;

            // The trailing slash is required so "api/chat" resolves under the base path.
            client.BaseAddress = BuildOllamaBaseAddress(portfolioOptions.OllamaBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(portfolioOptions.OllamaTimeoutSeconds);
        });

        services.AddScoped<AgentRunContext>();
        services.AddScoped<IAgentTool, ListInputDocumentsTool>();
        services.AddScoped<IAgentTool, ExtractDocumentTool>();
        services.AddScoped<IAgentTool, SeedDocumentTool>();
        services.AddScoped<IAgentTool, GetRunSummaryTool>();
        services.AddScoped<AgentToolRegistry>();
        services.AddScoped<IAgentLoop, AgentLoop>();

        services.AddScoped<SyntheticPortfolioOrchestratorService>();
        services.AddScoped<AgentPortfolioOrchestrator>();
        services.AddScoped<ISyntheticPortfolioOrchestrator>(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<SyntheticPortfolioOptions>>().Value.UseAgent
                ? serviceProvider.GetRequiredService<AgentPortfolioOrchestrator>()
                : serviceProvider.GetRequiredService<SyntheticPortfolioOrchestratorService>());

        services.AddHostedService<SyntheticPortfolioHostedService>();
        return services;
    }
    private static Uri BuildOllamaBaseAddress(string ollamaBaseUrl)
    {
        var baseUri = new Uri(ollamaBaseUrl, UriKind.Absolute);

        // A trailing separator is required so "api/chat" resolves under the base path.
        return new UriBuilder(baseUri)
        {
            Path = baseUri.AbsolutePath.TrimEnd(UriPathSeparator) + UriPathSeparator
        }.Uri;
    }

    private static string GetConnectionString(
        IConfiguration configuration,
        string name,
        string? defaultConnection)
    {
        var connectionString = configuration.GetConnectionString(name);
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        if (!string.IsNullOrWhiteSpace(defaultConnection))
        {
            return defaultConnection;
        }

        throw new InvalidOperationException(
            $"ConnectionStrings:{name} or ConnectionStrings:DefaultConnection is required.");
    }
}
