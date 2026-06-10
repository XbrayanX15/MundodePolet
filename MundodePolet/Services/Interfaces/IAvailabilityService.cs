using MundodePolet.Models.Domain;

namespace MundodePolet.Services.Interfaces;

/// <summary>
/// Interfaz para el servicio de disponibilidad
/// </summary>
public interface IAvailabilityService
{
    /// <summary>
    /// Obtiene el calendario de disponibilidad para un mes
    /// </summary>
    Task<Dictionary<DateTime, string>> GetMonthAvailabilityAsync(int month, int year);

    /// <summary>
    /// Obtiene los horarios disponibles para una fecha específica
    /// </summary>
    Task<List<(TimeSpan start, TimeSpan end)>> GetAvailableTimeslotsAsync(DateTime date);

    /// <summary>
    /// Verifica si una fecha está disponible para reservación
    /// </summary>
    Task<bool> IsDateAvailableForReservationAsync(DateTime date);

    /// <summary>
    /// Verifica si un horario está disponible para una cita
    /// </summary>
    Task<bool> IsTimeSlotAvailableAsync(DateTime date, TimeSpan time);

    /// <summary>
    /// Obtiene todas las fechas ocupadas
    /// </summary>
    Task<List<DateTime>> GetOccupiedDatesAsync();
}
