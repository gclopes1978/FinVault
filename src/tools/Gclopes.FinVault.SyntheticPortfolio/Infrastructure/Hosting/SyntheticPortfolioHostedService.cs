using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Hosting;

public sealed class SyntheticPortfolioHostedService(
    IServiceScopeFactory scopeFactory,
    IHostApplicationLifetime applicationLifetime,
    ILogger<SyntheticPortfolioHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        try
        {
            logger.LogInformation(
                "SyntheticPortfolio execution started.");

            await using var scope = scopeFactory.CreateAsyncScope();

            var orchestrator = scope.ServiceProvider
                .GetRequiredService<ISyntheticPortfolioOrchestrator>();

            await orchestrator.ExecuteAsync(stoppingToken);

            logger.LogInformation(
                "SyntheticPortfolio execution completed successfully.");
        }
        catch (OperationCanceledException exception)
            when (stoppingToken.IsCancellationRequested)
        {   
            logger.LogWarning(
                exception,
                "SyntheticPortfolio execution was cancelled.");
        }
        catch (Exception exception)
        {
            Environment.ExitCode = 1;

            logger.LogCritical(
                exception,
                "SyntheticPortfolio execution failed.");
        }
        finally
        {
            applicationLifetime.StopApplication();
        }
    }
}