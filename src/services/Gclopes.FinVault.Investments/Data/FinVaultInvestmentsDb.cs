using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.Investments.Data;

public class FinVaultInvestmentsDb(
    DbContextOptions<FinVaultInvestmentsDb> options)
    : DbContext(options)
{
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<XtbTransaction> XtbTransactions => Set<XtbTransaction>();
    public DbSet<Trading212Transaction> Trading212Transactions => Set<Trading212Transaction>();
    public DbSet<Trading212Position> Trading212Positions => Set<Trading212Position>();
    public DbSet<Trading212CashTransaction> Trading212CashTransactions => Set<Trading212CashTransaction>();
    public DbSet<Trading212Dividend> Trading212Dividends => Set<Trading212Dividend>();
    public DbSet<Trading212CryptoTransaction> Trading212CryptoTransactions => Set<Trading212CryptoTransaction>();
    public DbSet<Trading212CryptoPosition> Trading212CryptoPositions => Set<Trading212CryptoPosition>();
    public DbSet<Trading212CryptoCashTransaction> Trading212CryptoCashTransactions => Set<Trading212CryptoCashTransaction>();
    public DbSet<Trading212PdfStatement> Trading212PdfStatements => Set<Trading212PdfStatement>();
    public DbSet<XtbClosedPosition> XtbClosedPositions => Set<XtbClosedPosition>();
    public DbSet<XtbCashOperation> XtbCashOperations => Set<XtbCashOperation>();
    public DbSet<XtbOpenPosition> XtbOpenPositions => Set<XtbOpenPosition>();

    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<decimal>()
            .HavePrecision(18, 8);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(FinVaultInvestmentsDb).Assembly);

    }
}