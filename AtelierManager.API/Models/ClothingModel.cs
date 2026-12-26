namespace AtelierManager.API.Models;

public class ClothingModel
{
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Sketch { get; set; }
    public string? RecommendedMaterials { get; set; }
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
}