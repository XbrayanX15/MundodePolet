using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Elemento de galería (foto, video, recorrido 360)
/// </summary>
public class GalleryItem
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// URL de la imagen
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Categoría del elemento
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Descripción del elemento
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Orden de visualización
    /// </summary>
    public int Order { get; set; } = 0;

    /// <summary>
    /// Tipo de media
    /// </summary>
    public MediaType MediaType { get; set; } = MediaType.Image;

    /// <summary>
    /// URL para incrustar (si es video o 360)
    /// </summary>
    public string? EmbedUrl { get; set; }

    /// <summary>
    /// Indica si está activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// ID del usuario que subió el elemento
    /// </summary>
    public int? UploadedByUserId { get; set; }

    // Relaciones
    public virtual User? UploadedByUser { get; set; }
}
