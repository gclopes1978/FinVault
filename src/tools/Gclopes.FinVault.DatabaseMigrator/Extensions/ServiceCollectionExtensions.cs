using Gclopes.FinVault.CurrentAccount.Data;
using Gclopes.FinVault.DatabaseMigrator.Interfaces;
using Gclopes.FinVault.DatabaseMigrator.Migrations;
using Gclopes.FinVault.DatabaseMigrator.Services;
using Gclopes.FinVault.DocumentIngestion.Data;
using Gclopes.FinVault.Identity.Data;
using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.PensionPlans.Data;
using Gclopes.FinVault.SavingsCertificates.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gclopes.FinVault.DatabaseMigrator.Extensions;

/// <summary>
/// Provides dependency injection extensions for the database migrator.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers FinVault database migration services.
    /// </summary>
    public static IServiceCollection AddFinVaultDatabaseMigrator(
        this IServiceCollection services)
    {
        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<CurrentAccountDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "CurrentAccount"));

        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<DocumentIngestionDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "DocumentIngestion"));

        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<IdentityDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "Identity",
                (options, connectionString) =>
                    options.UseSqlServer(
                        connectionString,
                        sql => sql.MigrationsAssembly(
                            typeof(IdentityDbContext)
                                .Assembly.FullName))));

        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<InvestmentsDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "Investments"));

        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<PensionPlansDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "PensionPlans"));

        services.AddTransient<IDatabaseMigration>(sp =>
            new DatabaseMigration<SavingsBondDbContext>(
                sp.GetRequiredService<IConfiguration>(),
                "SavingsCertificates"));

        services.AddTransient<DatabaseMigrationRunner>();

        return services;
    }
}