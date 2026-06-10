namespace MundodePolet.Models.Domain;

/// <summary>
/// Pregunta frecuente
/// </summary>
public class FAQ
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Pregunta
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Respuesta
    /// </summary>
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// Categoría
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Orden de visualización
    /// </summary>
    public int Order { get; set; } = 0;

    /// <summary>
    /// Indica si está activa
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
}
