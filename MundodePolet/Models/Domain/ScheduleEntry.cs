using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Configuración de horarios de visita
/// </summary>
public class ScheduleEntry
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Día de la semana (0=Lunes, 6=Domingo)
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// Hora de inicio
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// Hora de finalización
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Duración de cada bloque en minutos (default 30)
    /// </summary>
    public int BlockDurationMinutes { get; set; } = 30;

    /// <summary>
    /// Indica si este horario está activo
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

    /// <summary>
    /// Obtiene el nombre del día en español
    /// </summary>
    public string GetDayName() => DayOfWeek switch
    {
        0 => "Lunes",
        1 => "Martes",
        2 => "Miércoles",
        3 => "Jueves",
        4 => "Viernes",
        5 => "Sábado",
        6 => "Domingo",
        _ => "Desconocido"
    };

    /// <summary>
    /// Genera los bloques de horarios disponibles para este día
    /// </summary>
    public List<(TimeSpan start, TimeSpan end)> GenerateTimeBlocks()
    {
        var blocks = new List<(TimeSpan, TimeSpan)>();
        var current = StartTime;
        var duration = TimeSpan.FromMinutes(BlockDurationMinutes);

        while (current.Add(duration) <= EndTime)
        {
            blocks.Add((current, current.Add(duration)));
            current = current.Add(duration);
        }

        return blocks;
    }
}
