using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Cita de visita al salón
/// </summary>
public class Appointment
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Folio único de referencia (ej: CITA-20240316-001)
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
    /// Fecha de la cita
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Hora de la cita
    /// </summary>
    public TimeSpan AppointmentTime { get; set; }

    /// <summary>
    /// Estado actual de la cita
    /// </summary>
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    /// <summary>
    /// Notas del administrador
    /// </summary>
    public string? AdminNotes { get; set; }

    /// <summary>
    /// ID del administrador que gestionó la cita
    /// </summary>
    public int? ManagedByUserId { get; set; }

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
    public virtual User? ManagedByUser { get; set; }

    /// <summary>
    /// Calcula la duración de la cita en minutos
    /// </summary>
    public int GetDurationMinutes() => 30; // Duración estándar

    /// <summary>
    /// Calcula la hora de fin de la cita
    /// </summary>
    public TimeSpan GetEndTime() => AppointmentTime.Add(TimeSpan.FromMinutes(GetDurationMinutes()));
}
