using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data.Configuration;

/// <summary>
/// Configuración de la entidad Reservation
/// </summary>
public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Folio)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.Folio)
            .IsUnique();

        builder.Property(x => x.ClientName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.ClientEmail)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.ClientPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.CelebrantName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Theme)
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.Package)
            .WithMany(p => p.Reservations)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ManagedByUser)
            .WithMany(u => u.ReservationsManaged)
            .HasForeignKey(x => x.ManagedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ToTable("Reservations");

        // Índices para mejorar consultas
        builder.HasIndex(x => x.EventDate)
            .IsUnique()
            .HasFilter("[Status] IN (1, 2)"); // Solo contar Requested y Reserved como ocupadas

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.ClientEmail);
    }
}
