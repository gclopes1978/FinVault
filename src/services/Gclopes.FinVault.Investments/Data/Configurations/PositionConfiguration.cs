using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class PositionConfiguration
    : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> entity)
    {
        entity.HasKey(x => new { x.Id, x.UserId });
        
        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        entity.Property(x => x.Symbol)
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.UserId)
            .HasMaxLength(450)
            .IsRequired();

        entity.Property(x => x.Source)
            .IsRequired();

        entity.HasIndex(x => new
        {
            x.UserId,
            x.Symbol,
            x.Source,
            x.AssetClass
        })
            .IsUnique();
    }
}