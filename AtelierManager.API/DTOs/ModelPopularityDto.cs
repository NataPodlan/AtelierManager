namespace AtelierManager.API.DTOs;

public class ModelPopularityDto
{
    public int ModelId { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public int OrderCount { get; set; }
}