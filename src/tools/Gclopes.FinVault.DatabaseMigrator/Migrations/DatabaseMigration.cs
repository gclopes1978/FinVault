using Gclopes.FinVault.DatabaseMigrator.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Gclopes.FinVault.DatabaseMigrator.Migrations;

/// <summary>
/// Applies database migrations for a specified microservice.
/// </summary>
public sealed class DatabaseMigration<TContext>(
    IConfiguration configuration,
    string serviceName,
    Action<DbContextOptionsBuilder, string>? configure = null)
    : IDatabaseMigration
    where TContext : DbContext
{
    public string ServiceName => serviceName;

    public async Task MigrateAsync(
        CancellationToken cancellationToken = default)
    {
        var connectionString =
            configuration.GetConnectionString(serviceName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:{serviceName} was not configured.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<TContext>();

        if (configure is not null)
        {
            configure(optionsBuilder, connectionString);
        }
        else
        {
            optionsBuilder.UseSqlServer(connectionString);
        }

        await using var dbContext =
            (TContext)Activator.CreateInstance(
                typeof(TContext),
                optionsBuilder.Options)!;

        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}