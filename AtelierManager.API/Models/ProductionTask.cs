namespace AtelierManager.API.Models;

public class ProductionTask
{
    public int TaskId { get; set; }
    public int OrderId { get; set; }
    public string Instructions { get; set; } = string.Empty;
}