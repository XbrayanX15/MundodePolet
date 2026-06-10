using MundodePolet.Data;
using MundodePolet.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MundodePolet.Services.Implementation;

/// <summary>
/// Servicio para generar folios únicos
/// </summary>
public class FolioService : IFolioService
{
    private readonly MundodePoletDbContext _dbContext;

    public FolioService(MundodePoletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Genera un folio único para cita: CITA-YYYYMMDD-NNN
    /// </summary>
    public async Task<string> GenerateAppointmentFolioAsync()
    {
        var today = DateTime.Today;
        var prefix = $"CITA-{today:yyyyMMdd}";

        var lastFolio = await _dbContext.Appointments
            .Where(a => a.Folio.StartsWith(prefix))
            .OrderByDescending(a => a.Folio)
            .FirstOrDefaultAsync();

        var number = 1;
        if (lastFolio != null)
        {
            var lastNumber = int.Parse(lastFolio.Folio.Substring(prefix.Length + 1));
            number = lastNumber + 1;
        }

        return $"{prefix}-{number:D3}";
    }

    /// <summary>
    /// Genera un folio único para reservación: RESERV-YYYYMMDD-NNN
    /// </summary>
    public async Task<string> GenerateReservationFolioAsync()
    {
        var today = DateTime.Today;
        var prefix = $"RESERV-{today:yyyyMMdd}";

        var lastFolio = await _dbContext.Reservations
            .Where(r => r.Folio.StartsWith(prefix))
            .OrderByDescending(r => r.Folio)
            .FirstOrDefaultAsync();

        var number = 1;
        if (lastFolio != null)
        {
            var lastNumber = int.Parse(lastFolio.Folio.Substring(prefix.Length + 1));
            number = lastNumber + 1;
        }

        return $"{prefix}-{number:D3}";
    }
}
