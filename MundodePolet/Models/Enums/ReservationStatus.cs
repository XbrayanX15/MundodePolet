namespace MundodePolet.Models.Enums;

/// <summary>
/// Estados posibles de una reservación
/// </summary>
public enum ReservationStatus
{
    /// <summary>
    /// Disponible (no hay reservación)
    /// </summary>
    Available = 0,

    /// <summary>
    /// Solicitud pendiente de aprobación
    /// </summary>
    Requested = 1,

    /// <summary>
    /// Reservación aprobada y confirmada
    /// </summary>
    Reserved = 2,

    /// <summary>
    /// Evento realizado
    /// </summary>
    Occupied = 3,

    /// <summary>
    /// Solicitud rechazada
    /// </summary>
    Rejected = 4,

    /// <summary>
    /// Reservación cancelada
    /// </summary>
    Cancelled = 5
}
