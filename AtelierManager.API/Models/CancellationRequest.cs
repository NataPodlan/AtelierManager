namespace AtelierManager.API.Models;

public class CancellationRequest
{
    public int RequestId { get; set; }

    public int OrderId { get; set; }

    public string Reason { get; set; } = string.Empty;
}