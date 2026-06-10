namespace MundodePolet.Models.DTOs.Response;

/// <summary>
/// DTO de respuesta para paquete
/// </summary>
public class PackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public decimal DurationHours { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Features { get; set; } = new();
}
