namespace MundodePolet.Models.Enums;

/// <summary>
/// Estados posibles de una cita de visita
/// </summary>
public enum AppointmentStatus
{
    /// <summary>
    /// Pendiente de aprobación
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Aprobada por el administrador
    /// </summary>
    Approved = 1,

    /// <summary>
    /// Rechazada por el administrador
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Cancelada por cliente o sistema
    /// </summary>
    Cancelled = 3,

    /// <summary>
    /// Completada (visita realizada)
    /// </summary>
    Completed = 4,

    /// <summary>
    /// No asistió el cliente
    /// </summary>
    NoShow = 5
}
