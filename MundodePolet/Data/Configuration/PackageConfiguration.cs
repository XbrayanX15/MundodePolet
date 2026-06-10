using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data.Configuration;

/// <summary>
/// Configuración de la entidad Package
/// </summary>
public class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Description)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(10, 2);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasMany(x => x.Features)
            .WithOne(f => f.Package)
            .HasForeignKey(f => f.PackageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Reservations)
            .WithOne(r => r.Package)
            .HasForeignKey(r => r.PackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("Packages");

        builder.HasIndex(x => x.IsActive);
    }
}
