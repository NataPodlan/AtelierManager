namespace AtelierManager.API.DTOs;

public class ProductionTaskDto
{
    public int TaskId { get; set; }
    public int OrderId { get; set; }
    public DateTime CreationDate { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public DateTime? TransferToProductionDate { get; set; }

    public List<StageAssignmentDto> Stages { get; set; } = new();
}