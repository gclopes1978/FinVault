using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212PdfStatementConfiguration
    : IEntityTypeConfiguration<Trading212PdfStatement>
{
    public void Configure(EntityTypeBuilder<Trading212PdfStatement> entity)
    {
        // Primary key
        entity.HasKey(x => new { x.Id, x.UserId });

        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        // User isolation
        entity.Property(x => x.UserId)
            .HasMaxLength(450)
            .IsRequired();

        // Source document
        entity.Property(x => x.SourceDocumentId)
            .HasMaxLength(128)
            .IsRequired();

        entity.HasIndex(x => new { x.UserId, x.SourceDocumentId })
            .IsUnique();

        // Raw parser data
        entity.Property(x => x.DataJson)
            .IsRequired();

        // Audit
        entity.Property(x => x.ImportedAtUtc)
            .IsRequired();
    }
}