namespace MundodePolet.Models.Domain;

/// <summary>
/// Mensaje de contacto desde el formulario público
/// </summary>
public class ContactForm
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del remitente
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Teléfono
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Mensaje
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Indica si ha sido leído
    /// </summary>
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de lectura
    /// </summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// ID del usuario que leyó
    /// </summary>
    public int? ReadByUserId { get; set; }

    // Relaciones
    public virtual User? ReadByUser { get; set; }
}
