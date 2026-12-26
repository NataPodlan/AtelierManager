namespace AtelierManager.API.DTOs;

public class OrderListDto
{
    public int OrderId { get; set; }
    public int ApplicationId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime PlannedReadyDate { get; set; }
    public string? Status { get; set; }
}