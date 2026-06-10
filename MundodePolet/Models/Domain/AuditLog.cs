namespace MundodePolet.Models.Domain;

/// <summary>
/// Log de auditoría para rastrear cambios administrativos
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID del usuario que realizó la acción
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Tipo de acción (Create, Update, Delete, Approve, Reject, etc.)
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de entidad afectada
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// ID de la entidad afectada
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Valores anteriores en formato JSON
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// Valores nuevos en formato JSON
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Dirección IP del usuario
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User Agent del navegador
    /// </summary>
    public string? UserAgent { get; set; }

    // Relaciones
    public virtual User User { get; set; } = null!;
}
