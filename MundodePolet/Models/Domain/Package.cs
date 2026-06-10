using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Paquete de evento disponible
/// </summary>
public class Package
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del paquete
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Precio del paquete
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Capacidad máxima de personas
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Duración en horas
    /// </summary>
    public decimal DurationHours { get; set; }

    /// <summary>
    /// URL de la imagen destacada
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Orden de visualización
    /// </summary>
    public int Order { get; set; } = 0;

    /// <summary>
    /// Indica si el paquete está activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de última actualización
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Relaciones
    public virtual ICollection<PackageFeature> Features { get; set; } = new List<PackageFeature>();
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
