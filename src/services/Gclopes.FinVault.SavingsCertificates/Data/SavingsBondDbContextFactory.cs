using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.SavingsCertificates.Data;

public sealed class SavingsBondDbContextFactory
    : IDesignTimeDbContextFactory<SavingsBondDbContext>
{
    public SavingsBondDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__SavingsCertificates");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings__SavingsCertificates environment variable is not configured.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<SavingsBondDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new SavingsBondDbContext(optionsBuilder.Options);
    }
}