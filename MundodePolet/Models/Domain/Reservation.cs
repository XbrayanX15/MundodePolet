using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Reservación de fecha para evento
/// </summary>
public class Reservation
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Folio único de referencia (ej: RESERV-20240301-001)
    /// </summary>
    public string Folio { get; set; } = string.Empty;

    /// <summary>
    /// Nombre completo del cliente
    /// </summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico del cliente
    /// </summary>
    public string ClientEmail { get; set; } = string.Empty;

    /// <summary>
    /// Número telefónico del cliente
    /// </summary>
    public string ClientPhone { get; set; } = string.Empty;

    /// <summary>
    /// Fecha del evento
    /// </summary>
    public DateTime EventDate { get; set; }

    /// <summary>
    /// Motivo del evento
    /// </summary>
    public EventReason EventReason { get; set; }

    /// <summary>
    /// Nombre del festejado
    /// </summary>
    public string CelebrantName { get; set; } = string.Empty;

    /// <summary>
    /// Edad del festejado
    /// </summary>
    public int? CelebrantAge { get; set; }

    /// <summary>
    /// Temática del evento
    /// </summary>
    public string? Theme { get; set; }

    /// <summary>
    /// ID del paquete seleccionado
    /// </summary>
    public int PackageId { get; set; }

    /// <summary>
    /// Estado actual de la reservación
    /// </summary>
    public ReservationStatus Status { get; set; } = ReservationStatus.Available;

    /// <summary>
    /// Notas adicionales del cliente
    /// </summary>
    public string? AdditionalNotes { get; set; }

    /// <summary>
    /// Notas del administrador
    /// </summary>
    public string? AdminNotes { get; set; }

    /// <summary>
    /// ID del administrador que gestionó la reservación
    /// </summary>
    public int? ManagedByUserId { get; set; }

    /// <summary>
    /// Capacidad confirmada para el evento
    /// </summary>
    public int? ConfirmedCapacity { get; set; }

    /// <summary>
    /// Fecha de creación de la solicitud
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de última actualización
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Fecha en que fue aprobada
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Razón del rechazo (si aplica)
    /// </summary>
    public string? RejectionReason { get; set; }

    // Relaciones
    public virtual Package Package { get; set; } = null!;
    public virtual User? ManagedByUser { get; set; }
}
