using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.PensionPlans.Data
{
    public class PensionPlansDbContext(DbContextOptions<PensionPlansDbContext> options) : DbContext(options)
    {
        public DbSet<PensionInsuranceMovementEntity> PensionInsuranceMovement => Set<PensionInsuranceMovementEntity>();

        public DbSet<PensionFundMovementEntity> PensionFundMovement => Set<PensionFundMovementEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PensionInsuranceMovementEntity>(entity =>
            {
                entity.ToTable("PensionInsuranceMovements");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.HasIndex(e => new { e.UserId, e.Date });
                entity.Property(e => e.Movement).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Receipt).HasMaxLength(100);
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.Debit).HasPrecision(18, 2);
                entity.Property(e => e.Credit).HasPrecision(18, 2);
                entity.Property(e => e.Balance).HasPrecision(18, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
            modelBuilder.Entity<PensionFundMovementEntity>(entity =>
            {
                entity.ToTable("PensionFundMovements");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.HasIndex(e => new { e.UserId, e.Date });
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.Quantity).HasPrecision(18, 4);
                entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
                entity.Property(e => e.Valuation).HasPrecision(18, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
