using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data.Configuration;

/// <summary>
/// Configuración de la entidad Appointment
/// </summary>
public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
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

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.ManagedByUser)
            .WithMany(u => u.AppointmentsManaged)
            .HasForeignKey(x => x.ManagedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ToTable("Appointments");

        // Índices para mejorar consultas
        builder.HasIndex(x => x.AppointmentDate);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.ClientEmail);
    }
}
