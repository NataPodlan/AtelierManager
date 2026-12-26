using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class ProductionRequestDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Range(1, int.MaxValue)]
    public int CutterId { get; set; }

    [Range(1, int.MaxValue)]
    public int SeamstressId { get; set; }

    [Required]
    [StringLength(500)]
    public string Instructions { get; set; } = string.Empty;
}