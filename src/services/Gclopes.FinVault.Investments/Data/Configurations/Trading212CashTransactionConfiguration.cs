using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212CashTransactionConfiguration
    : IEntityTypeConfiguration<Trading212CashTransaction>
{
    public void Configure(EntityTypeBuilder<Trading212CashTransaction> entity)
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

        // Cash transaction fields
        entity.Property(x => x.Time)
            .HasMaxLength(32);

        entity.Property(x => x.Type)
            .HasMaxLength(256);

        entity.Property(x => x.Amount)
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
            x.Time
        });
    }
}