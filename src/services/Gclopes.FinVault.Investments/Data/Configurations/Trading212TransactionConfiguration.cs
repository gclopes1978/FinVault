using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212TransactionConfiguration
    : IEntityTypeConfiguration<Trading212Transaction>
{
    public void Configure(EntityTypeBuilder<Trading212Transaction> entity)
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
        entity.HasOne(x => x.Trading212PdfStatement)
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

        // Transaction fields
        entity.Property(x => x.ExecutionDate)
            .HasMaxLength(32);

        entity.Property(x => x.Instrument)
            .HasMaxLength(128);

        entity.Property(x => x.Isin)
            .HasMaxLength(12);

        entity.Property(x => x.OrderId)
            .HasMaxLength(64);

        entity.Property(x => x.Direction)
            .HasMaxLength(32);

        entity.Property(x => x.Quantity)
            .HasMaxLength(64);

        entity.Property(x => x.ExecutionPrice)
            .HasMaxLength(64);

        entity.Property(x => x.ExecutionValue)
            .HasMaxLength(64);

        entity.Property(x => x.OrderType)
            .HasMaxLength(32);

        entity.Property(x => x.ExecutionVenue)
            .HasMaxLength(64);

        entity.Property(x => x.Session)
            .HasMaxLength(64);

        entity.Property(x => x.ExchangeRate)
            .HasMaxLength(64);

        entity.Property(x => x.ExchangeFee)
            .HasMaxLength(64);

        entity.Property(x => x.ExchangeAndGovernmentTaxes)
            .HasMaxLength(64);

        entity.Property(x => x.ReturnValue)
            .HasMaxLength(64);

        entity.Property(x => x.FinalValue)
            .HasMaxLength(64);

        // Indexes
        entity.HasIndex(x => new
        {
            x.UserId,
            x.Trading212PdfStatementId
        });

        entity.HasIndex(x => new
        {
            x.UserId,
            x.OrderId
        });

        entity.HasIndex(x => new
        {
            x.UserId,
            x.ExecutionDate
        });
    }
}