namespace AtelierManager.API.DTOs;

public class ClientOrderDto
{
    public int OrderId { get; set; }
    public int ApplicationId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Characteristics { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public DateTime PlannedReadyDate { get; set; }
    public string? Status { get; set; }
}