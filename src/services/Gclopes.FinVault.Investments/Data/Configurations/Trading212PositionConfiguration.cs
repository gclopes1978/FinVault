using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212PositionConfiguration
    : IEntityTypeConfiguration<Trading212Position>
{
    public void Configure(EntityTypeBuilder<Trading212Position> entity)
    {
        // Primary key
        entity.HasKey(x => new { x.UserId, x.Id });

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

        // Position fields
        entity.Property(x => x.Instrument).HasMaxLength(128);
        entity.Property(x => x.Isin).HasMaxLength(12);
        entity.Property(x => x.Quantity).HasMaxLength(64);
        entity.Property(x => x.AveragePrice).HasMaxLength(64);
        entity.Property(x => x.CurrentPrice).HasMaxLength(64);
        entity.Property(x => x.InstrumentCurrencyReturn).HasMaxLength(64);
        entity.Property(x => x.InstrumentCurrencyValue).HasMaxLength(64);
        entity.Property(x => x.ExchangeRate).HasMaxLength(64);
        entity.Property(x => x.AccountCurrencyReturn).HasMaxLength(64);
        entity.Property(x => x.AccountCurrencyValue).HasMaxLength(64);

        // Indexes
        entity.HasIndex(x => new { x.UserId, x.Trading212PdfStatementId });
        entity.HasIndex(x => new { x.UserId, x.Isin });
    }
}