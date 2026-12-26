using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class ModelRequestDto
{
    [Required(ErrorMessage = "Укажите название модели")]
    [StringLength(100)]
    public string ModelName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(255)]
    public string? Sketch { get; set; }

    [StringLength(500)]
    public string? RecommendedMaterials { get; set; }

    [Required(ErrorMessage = "Укажите базовую стоимость")]
    [Range(0, 99999999.99, ErrorMessage = "Некорректная базовая стоимость")]
    public decimal? BasePrice { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}