namespace AtelierManager.API.DTOs;

public class ApplicationListDto
{
    public int ApplicationId { get; set; }
    public DateTime ApplicationDate { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int? ModelId { get; set; }
    public string? ModelName { get; set; }
    public DateTime? DesiredDeadline { get; set; }
    public string? Status { get; set; }
}