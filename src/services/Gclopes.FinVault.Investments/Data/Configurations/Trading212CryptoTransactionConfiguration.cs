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
        entity.HasKey(x => new { x.Id, x.UserId });

        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        entity.Property(x => x.UserId)
            .HasMaxLength(450)
            .IsRequired();

        entity.Property(x => x.ExecutionId)
            .HasMaxLength(128)
            .IsRequired();

        entity.Property(x => x.OrderId)
            .HasMaxLength(128)
            .IsRequired();

        entity.Property(x => x.AssetSymbol)
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.Direction)
            .HasMaxLength(16)
            .IsRequired();

        entity.HasIndex(x => new { x.UserId, x.ExecutionId })
            .IsUnique();

        entity.HasIndex(x => new { x.UserId, x.Time });
    }
}