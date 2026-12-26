namespace AtelierManager.API.DTOs;

public class ClientApplicationDto
{
    public int ApplicationId { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string Requirements { get; set; } = string.Empty;
    public string? PreferredMaterial { get; set; }
    public string? PreferredColor { get; set; }
    public DateTime? DesiredDeadline { get; set; }
    public int? ModelId { get; set; }
    public string? ModelName { get; set; }
    public string? Status { get; set; }
}