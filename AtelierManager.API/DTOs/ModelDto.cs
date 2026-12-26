namespace AtelierManager.API.DTOs;

public class ModelDto
{
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Sketch { get; set; }
    public string? RecommendedMaterials { get; set; }
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}