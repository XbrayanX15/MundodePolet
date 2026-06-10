using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data.Configuration;

/// <summary>
/// Configuración de la entidad FAQ
/// </summary>
public class FAQConfiguration : IEntityTypeConfiguration<FAQ>
{
    public void Configure(EntityTypeBuilder<FAQ> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Question)
            .IsRequired();

        builder.Property(x => x.Answer)
            .IsRequired();

        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable("FAQs");

        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.IsActive);
    }
}
