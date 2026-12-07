using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212CryptoPositionConfiguration
    : IEntityTypeConfiguration<Trading212CryptoPosition>
{
    public void Configure(EntityTypeBuilder<Trading212CryptoPosition> entity)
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

        // Cryptocurrency position fields
        entity.Property(x => x.AssetSymbol).HasMaxLength(32);
        entity.Property(x => x.AssetName).HasMaxLength(128);
        entity.Property(x => x.Quantity).HasMaxLength(64);
        entity.Property(x => x.OpenPrice).HasMaxLength(64);
        entity.Property(x => x.CurrentPrice).HasMaxLength(64);
        entity.Property(x => x.UnrealizedProfitLoss).HasMaxLength(64);
        entity.Property(x => x.Value).HasMaxLength(64);

        // Indexes
        entity.HasIndex(x => new { x.UserId, x.Trading212PdfStatementId });
        entity.HasIndex(x => new { x.UserId, x.AssetSymbol });
    }
}