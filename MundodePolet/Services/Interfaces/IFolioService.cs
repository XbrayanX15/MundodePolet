using MundodePolet.Models.Domain;

namespace MundodePolet.Services.Interfaces;

/// <summary>
/// Interfaz para el servicio de generación de folios únicos
/// </summary>
public interface IFolioService
{
    /// <summary>
    /// Genera un folio único para una cita
    /// </summary>
    Task<string> GenerateAppointmentFolioAsync();

    /// <summary>
    /// Genera un folio único para una reservación
    /// </summary>
    Task<string> GenerateReservationFolioAsync();
}
