using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.PensionPlans.Data;

public sealed class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<PensionPlansDbContext>
{
    public PensionPlansDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<PensionPlansDbContext>();
        
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PensionPlans") ?? throw new InvalidOperationException("ConnectionStrings__PensionPlans environment variable is not configured.");

        optionsBuilder.UseSqlServer(connectionString);

        return new PensionPlansDbContext(optionsBuilder.Options);
    }
}