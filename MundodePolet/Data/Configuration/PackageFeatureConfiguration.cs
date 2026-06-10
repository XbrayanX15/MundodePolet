using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data.Configuration;

/// <summary>
/// Configuración de la entidad PackageFeature
/// </summary>
public class PackageFeatureConfiguration : IEntityTypeConfiguration<PackageFeature>
{
    public void Configure(EntityTypeBuilder<PackageFeature> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Feature)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(x => x.Package)
            .WithMany(p => p.Features)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("PackageFeatures");
    }
}
