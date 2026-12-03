using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.Investments.Data;

public class FinVaultInvestmentsDbFactory
    : IDesignTimeDbContextFactory<FinVaultInvestmentsDb>
{
    public FinVaultInvestmentsDb CreateDbContext(string[] args)
    {
        var connectionString =  Environment.GetEnvironmentVariable("ConnectionStrings__Investments")  ?? throw new InvalidOperationException("ConnectionStrings__Investments environment variable is not configured.");

        var options = new DbContextOptionsBuilder<FinVaultInvestmentsDb>()
            .UseSqlServer(connectionString)
            .Options;

        return new FinVaultInvestmentsDb(options);
    }
}