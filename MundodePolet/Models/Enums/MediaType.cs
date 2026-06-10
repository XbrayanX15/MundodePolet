namespace MundodePolet.Models.Enums;

/// <summary>
/// Tipo de elemento de galería
/// </summary>
public enum MediaType
{
    /// <summary>
    /// Imagen estática
    /// </summary>
    Image = 0,

    /// <summary>
    /// Video incrustado (YouTube, Vimeo, etc)
    /// </summary>
    Video = 1,

    /// <summary>
    /// Recorrido virtual 360°
    /// </summary>
    Virtual360 = 2
}
