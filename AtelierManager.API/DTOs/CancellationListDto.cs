namespace AtelierManager.API.DTOs;

public class CancellationListDto
{
    public int RequestId { get; set; }
    public int OrderId { get; set; }
    public DateTime RequestDate { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public decimal? ApprovedRefundAmount { get; set; }
    public string? Status { get; set; }
}