namespace AtelierManager.API.DTOs;

public class CancellationDto
{
    public int RequestId { get; set; }

    public int OrderId { get; set; }

    public DateTime RequestDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public decimal? ApprovedRefundAmount { get; set; }

    public string? Status { get; set; }

    public int? ManagerId { get; set; }

    public string? ManagerName { get; set; }

    public List<StatusHistoryDto> History { get; set; } = new();
}