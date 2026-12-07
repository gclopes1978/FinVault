using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

/// <summary>
/// Configures the Trading212 cryptocurrency transaction entity.
/// </summary>
public class Trading212CryptoTransactionConfiguration
    : IEntityTypeConfiguration<Trading212CryptoTransaction>
{
    public void Configure(
        EntityTypeBuilder<Trading212CryptoTransaction> entity)
    {
        // Primary key
        entity.HasKey(x => new { x.Id, x.UserId });

        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        // User isolation
        entity.Property(x => x.UserId)
            .HasMaxLength(450)
            .IsRequired();

        // Source PDF statement
        entity.HasOne<Trading212PdfStatement>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.Trading212PdfStatementId,
                x.UserId
            })
            .HasPrincipalKey(x => new
            {
                x.Id,
                x.UserId
            })
            .OnDelete(DeleteBehavior.Cascade);

        // Cryptocurrency transaction fields
        entity.Property(x => x.ExecutionDate).HasMaxLength(32);
        entity.Property(x => x.AssetSymbol).HasMaxLength(32);
        entity.Property(x => x.AssetName).HasMaxLength(128);
        entity.Property(x => x.OrderId).HasMaxLength(128);
        entity.Property(x => x.ExecutionId).HasMaxLength(128);
        entity.Property(x => x.Direction).HasMaxLength(32);
        entity.Property(x => x.Quantity).HasMaxLength(64);
        entity.Property(x => x.ExecutionPrice).HasMaxLength(64);
        entity.Property(x => x.Value).HasMaxLength(64);
        entity.Property(x => x.RealizedProfitLoss).HasMaxLength(64);

        // Indexes
        entity.HasIndex(x => new { x.UserId, x.Trading212PdfStatementId });
        entity.HasIndex(x => new { x.UserId, x.ExecutionId });
        entity.HasIndex(x => new { x.UserId, x.OrderId });
        entity.HasIndex(x => new { x.UserId, x.ExecutionDate });
    }
}