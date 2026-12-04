using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using System.Threading;

namespace Gclopes.FinVault.Investments.Tests.Data;

public class SqliteFinVaultInvestmentsDb(
    DbContextOptions<FinVaultInvestmentsDb> options)
    : FinVaultInvestmentsDb(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Position>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();
        
        modelBuilder.Entity<Trading212Transaction>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();

        modelBuilder.Entity<Trading212CryptoTransaction>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();

        modelBuilder.Entity<Trading212PdfStatement>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();

        modelBuilder.Entity<XtbClosedPosition>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();

        modelBuilder.Entity<XtbCashOperation>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();

        modelBuilder.Entity<XtbOpenPosition>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasValueGenerator<SqliteIntValueGenerator>();
    }
}

public sealed class SqliteIntValueGenerator : ValueGenerator<int>
{
    private static int _next;

    public override bool GeneratesTemporaryValues => false;

    public override int Next(EntityEntry entry)
    {
        return Interlocked.Increment(ref _next);
    }
}