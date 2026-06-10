namespace MundodePolet.Models.Domain;

/// <summary>
/// Configuración general del sistema
/// </summary>
public class Settings
{
    /// <summary>
    /// Identificador único (siempre 1)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del negocio
    /// </summary>
    public string BusinessName { get; set; } = "El Mundo de Polet";

    /// <summary>
    /// URL del logotipo
    /// </summary>
    public string? LogoUrl { get; set; }

    /// <summary>
    /// Color primario en formato hexadecimal
    /// </summary>
    public string PrimaryColor { get; set; } = "#FF69B4";

    /// <summary>
    /// Color secundario en formato hexadecimal
    /// </summary>
    public string SecondaryColor { get; set; } = "#FFB6C1";

    /// <summary>
    /// Teléfono de contacto
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Número de WhatsApp
    /// </summary>
    public string? WhatsApp { get; set; }

    /// <summary>
    /// Correo de contacto
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Dirección física
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Latitud para ubicación en mapa
    /// </summary>
    public decimal? Latitude { get; set; }

    /// <summary>
    /// Longitud para ubicación en mapa
    /// </summary>
    public decimal? Longitude { get; set; }

    /// <summary>
    /// Descripción general del salón
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Términos y condiciones
    /// </summary>
    public string? TermsAndConditions { get; set; }

    /// <summary>
    /// Política de cancelación
    /// </summary>
    public string? CancellationPolicy { get; set; }

    /// <summary>
    /// URL de Facebook
    /// </summary>
    public string? FacebookUrl { get; set; }

    /// <summary>
    /// URL de Instagram
    /// </summary>
    public string? InstagramUrl { get; set; }

    /// <summary>
    /// URL de YouTube
    /// </summary>
    public string? YouTubeUrl { get; set; }

    /// <summary>
    /// URL de TikTok
    /// </summary>
    public string? TikTokUrl { get; set; }

    /// <summary>
    /// Fecha de última actualización
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// ID del usuario que actualizó
    /// </summary>
    public int? UpdatedByUserId { get; set; }

    // Relaciones
    public virtual User? UpdatedByUser { get; set; }
    public DateTime CreatedAt { get; internal set; }
}
