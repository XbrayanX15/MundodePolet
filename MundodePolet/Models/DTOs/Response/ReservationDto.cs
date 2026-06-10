namespace MundodePolet.Models.DTOs.Response;

/// <summary>
/// DTO de respuesta para reservación
/// </summary>
public class ReservationDto
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string EventReason { get; set; } = string.Empty;
    public string CelebrantName { get; set; } = string.Empty;
    public int? CelebrantAge { get; set; }
    public string? Theme { get; set; }
    public PackageDto? Package { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? AdditionalNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
}
