using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gclopes.FinVault.Identity.Data;

/// <summary>
/// Creates IdentityDbContext instances during Entity Framework Core design-time operations.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    /// <summary>
    /// Creates a database context using the configured connection string.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>A configured IdentityDbContext instance.</returns>
    /// <summary>
    /// Creates a database context using the configured connection string.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>A configured IdentityDbContext instance.</returns>
    public IdentityDbContext CreateDbContext(string[] args)
    {
        // Read the connection string from environment variables.
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings__DefaultConnection environment variable is required.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<IdentityDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new IdentityDbContext(optionsBuilder.Options);
    }
}