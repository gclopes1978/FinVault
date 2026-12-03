using Gclopes.FinVault.Investments.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gclopes.FinVault.Investments.Data.Configurations;

public class Trading212PdfStatementConfiguration
    : IEntityTypeConfiguration<Trading212PdfStatement>
{
    public void Configure(EntityTypeBuilder<Trading212PdfStatement> entity)
    {
        entity.HasKey(statement => new { statement.Id, statement.UserId });
        
        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();
        
        entity.Property(statement => statement.SourceDocumentId)
            .HasMaxLength(128)
            .IsRequired();

        entity.Property(statement => statement.UserId)
            .HasMaxLength(450)
            .IsRequired();

        entity.HasIndex(statement => new { statement.UserId, statement.SourceDocumentId })
            .IsUnique();

        entity.Property(statement => statement.DataJson)
            .IsRequired();
    }
}
