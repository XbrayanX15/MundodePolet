namespace MundodePolet.Models.Domain;

/// <summary>
/// Característica de un paquete
/// </summary>
public class PackageFeature
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID del paquete
    /// </summary>
    public int PackageId { get; set; }

    /// <summary>
    /// Nombre de la característica
    /// </summary>
    public string Feature { get; set; } = string.Empty;

    /// <summary>
    /// Orden de visualización
    /// </summary>
    public int Order { get; set; } = 0;

    // Relaciones
    public virtual Package Package { get; set; } = null!;
}
