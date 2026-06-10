namespace MundodePolet.Models.DTOs.Request;

/// <summary>
/// DTO para crear una reservación
/// </summary>
public class CreateReservationDto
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
    /// Fecha del evento
    /// </summary>
    public DateTime EventDate { get; set; }

    /// <summary>
    /// Motivo del evento (Cumpleaños, Bautizo, etc.)
    /// </summary>
    public int EventReason { get; set; }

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
    /// Notas adicionales
    /// </summary>
    public string? AdditionalNotes { get; set; }

    /// <summary>
    /// Acepta términos y condiciones
    /// </summary>
    public bool AcceptsTerms { get; set; }
}
