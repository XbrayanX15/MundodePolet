using Microsoft.EntityFrameworkCore;
using MundodePolet.Data.Configuration;
using MundodePolet.Models.Domain;

namespace MundodePolet.Data;

/// <summary>
/// Contexto de base de datos para El Mundo de Polet
/// </summary>
public class MundodePoletDbContext : DbContext
{
    public MundodePoletDbContext(DbContextOptions<MundodePoletDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Package> Packages { get; set; } = null!;
    public DbSet<PackageFeature> PackageFeatures { get; set; } = null!;
    public DbSet<ScheduleEntry> ScheduleEntries { get; set; } = null!;
    public DbSet<GalleryItem> GalleryItems { get; set; } = null!;
    public DbSet<Settings> Settings { get; set; } = null!;
    public DbSet<FAQ> FAQs { get; set; } = null!;
    public DbSet<ContactForm> ContactForms { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar configuraciones
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
        modelBuilder.ApplyConfiguration(new PackageConfiguration());
        modelBuilder.ApplyConfiguration(new PackageFeatureConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationConfiguration());
        modelBuilder.ApplyConfiguration(new ScheduleEntryConfiguration());
        modelBuilder.ApplyConfiguration(new GalleryItemConfiguration());
        modelBuilder.ApplyConfiguration(new SettingsConfiguration());
        modelBuilder.ApplyConfiguration(new FAQConfiguration());
        modelBuilder.ApplyConfiguration(new ContactFormConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());

        // Seed de datos iniciales
        SeedInitialData(modelBuilder);
    }

    /// <summary>
    /// Siembra datos iniciales
    /// </summary>
    private void SeedInitialData(ModelBuilder modelBuilder)
    {
        // Usuario admin por defecto (contraseña hasheada será actualizada)
        // Esta es una contraseña temporal de demostración
        var adminId = 1;
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = adminId,
                Email = "admin@mundodepolet.com",
                FullName = "Administrador",
                PasswordHash = "$2a$11$...hashedPasswordWillBeSetOnFirstLogin", // Será reemplazada
                Role = Models.Enums.UserRole.SuperAdmin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Configuración inicial
        modelBuilder.Entity<Settings>().HasData(
            new Settings
            {
                Id = 1,
                BusinessName = "El Mundo de Polet",
                PrimaryColor = "#FF69B4",
                SecondaryColor = "#FFB6C1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );

        // Paquetes de ejemplo
        var packages = new[]
        {
            new Package
            {
                Id = 1,
                Name = "Paquete Básico",
                Description = "Perfecto para celebraciones pequeñas",
                Price = 500,
                Capacity = 50,
                DurationHours = 3,
                IsActive = true,
                Order = 1,
                CreatedAt = DateTime.UtcNow
            },
            new Package
            {
                Id = 2,
                Name = "Paquete Premium",
                Description = "La opción más popular con servicios adicionales",
                Price = 1000,
                Capacity = 100,
                DurationHours = 5,
                IsActive = true,
                Order = 2,
                CreatedAt = DateTime.UtcNow
            },
            new Package
            {
                Id = 3,
                Name = "Paquete Gold",
                Description = "Experiencia completa y personalizada",
                Price = 1500,
                Capacity = 150,
                DurationHours = 7,
                IsActive = true,
                Order = 3,
                CreatedAt = DateTime.UtcNow
            }
        };

        modelBuilder.Entity<Package>().HasData(packages);

        // Características de paquetes
        var features = new List<PackageFeature>
        {
            // Paquete Básico
            new() { Id = 1, PackageId = 1, Feature = "Uso del salón", Order = 1 },
            new() { Id = 2, PackageId = 1, Feature = "Juegos infantiles", Order = 2 },
            new() { Id = 3, PackageId = 1, Feature = "Mesitas y sillas", Order = 3 },

            // Paquete Premium
            new() { Id = 4, PackageId = 2, Feature = "Uso del salón completo", Order = 1 },
            new() { Id = 5, PackageId = 2, Feature = "Todos los juegos", Order = 2 },
            new() { Id = 6, PackageId = 2, Feature = "Mesas decoradas", Order = 3 },
            new() { Id = 7, PackageId = 2, Feature = "Servicio de meseros", Order = 4 },
            new() { Id = 8, PackageId = 2, Feature = "Piñata incluida", Order = 5 },

            // Paquete Gold
            new() { Id = 9, PackageId = 3, Feature = "Uso del salón completo", Order = 1 },
            new() { Id = 10, PackageId = 3, Feature = "Todos los juegos + inflables", Order = 2 },
            new() { Id = 11, PackageId = 3, Feature = "Decoración personalizada", Order = 3 },
            new() { Id = 12, PackageId = 3, Feature = "Meseros dedicados", Order = 4 },
            new() { Id = 13, PackageId = 3, Feature = "Piñata + recuerdos", Order = 5 },
            new() { Id = 14, PackageId = 3, Feature = "Fotógrafo profesional", Order = 6 },
            new() { Id = 15, PackageId = 3, Feature = "Torta personalizada", Order = 7 }
        };

        modelBuilder.Entity<PackageFeature>().HasData(features);

        // Horarios de visita (Lunes a Viernes)
        var schedules = new List<ScheduleEntry>
        {
            // Lunes
            new() { Id = 1, DayOfWeek = 0, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), BlockDurationMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow },
            // Martes
            new() { Id = 2, DayOfWeek = 1, StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(20, 0, 0), BlockDurationMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow },
            // Miércoles
            new() { Id = 3, DayOfWeek = 2, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), BlockDurationMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow },
            // Jueves
            new() { Id = 4, DayOfWeek = 3, StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(20, 0, 0), BlockDurationMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow },
            // Viernes
            new() { Id = 5, DayOfWeek = 4, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(20, 0, 0), BlockDurationMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<ScheduleEntry>().HasData(schedules);

        // FAQs iniciales
        var faqs = new List<FAQ>
        {
            new()
            {
                Id = 1,
                Question = "¿Cuál es el horario de atención?",
                Answer = "Nuestro horario de atención es de lunes a viernes de 9:00 AM a 7:00 PM. Contáctanos para consultar disponibilidad de fines de semana.",
                Category = "General",
                Order = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 2,
                Question = "¿Puedo cambiar la fecha de mi reservación?",
                Answer = "Las fechas no pueden ser modificadas por el cliente. En caso de necesitar cambio, contacta al administrador para evaluar posibilidades.",
                Category = "Reservaciones",
                Order = 2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 3,
                Question = "¿Qué incluye cada paquete?",
                Answer = "Cada paquete incluye uso del salón, juegos, y servicios adicionales según el nivel. Consulta nuestra sección de Paquetes para más detalles.",
                Category = "Paquetes",
                Order = 3,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        modelBuilder.Entity<FAQ>().HasData(faqs);
    }
}
