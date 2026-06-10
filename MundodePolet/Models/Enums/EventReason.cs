namespace MundodePolet.Models.Enums;

/// <summary>
/// Motivo del evento (para reservaciones)
/// </summary>
public enum EventReason
{
    /// <summary>
    /// Celebración de cumpleaños
    /// </summary>
    Birthday = 0,

    /// <summary>
    /// Ceremonia de graduación
    /// </summary>
    Graduation = 1,

    /// <summary>
    /// Ceremonia de bautizo
    /// </summary>
    Baptism = 2,

    /// <summary>
    /// Presentación en sociedad
    /// </summary>
    Presentation = 3,

    /// <summary>
    /// Fiesta temática
    /// </summary>
    ThemeParty = 4,

    /// <summary>
    /// Otro tipo de evento
    /// </summary>
    Other = 5
}
