namespace AtelierManager.API.DTOs;

public class OrderDto
{
    public int OrderId { get; set; }
    public int ApplicationId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int ManagerId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Characteristics { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string IndividualMeasurements { get; set; } = string.Empty;
    public string? SewingFeatures { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime PlannedReadyDate { get; set; }
    public string? Status { get; set; }
}