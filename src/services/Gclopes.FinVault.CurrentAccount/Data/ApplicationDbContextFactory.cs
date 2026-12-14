using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.CurrentAccount.Data;

public sealed class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<CurrentAccountDbContext>
{
    public CurrentAccountDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection was not found.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<CurrentAccountDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new CurrentAccountDbContext(optionsBuilder.Options);
    }
}