using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.Investments.Data;

public class FinVaultInvestmentsDbFactory
    : IDesignTimeDbContextFactory<InvestmentsDbContext>
{
    public InvestmentsDbContext CreateDbContext(string[] args)
    {
        var connectionString =  Environment.GetEnvironmentVariable("ConnectionStrings__Investments")  ?? throw new InvalidOperationException("ConnectionStrings__Investments environment variable is not configured.");

        var options = new DbContextOptionsBuilder<InvestmentsDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new InvestmentsDbContext(options);
    }
}