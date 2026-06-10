namespace MundodePolet.Models.DTOs.Request;

/// <summary>
/// DTO para crear una cita de visita
/// </summary>
public class CreateAppointmentDto
{
    /// <summary>
    /// Nombre completo del cliente
    /// </summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico
    /// </summary>
    public string ClientEmail { get; set; } = string.Empty;

    /// <summary>
    /// Teléfono
    /// </summary>
    public string ClientPhone { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de la cita (formato: YYYY-MM-DD)
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Hora de la cita (formato: HH:mm)
    /// </summary>
    public TimeSpan AppointmentTime { get; set; }
}
