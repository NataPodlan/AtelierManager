using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class ApplicationApproveDto : ApplicationDecisionDto
{
    [Required]
    [StringLength(500)]
    public string? Characteristics { get; set; }

    [Required]
    [StringLength(100)]
    public string? Material { get; set; }

    [Required]
    [StringLength(50)]
    public string? Color { get; set; }

    [Required]
    [StringLength(500)]
    public string? IndividualMeasurements { get; set; }

    [StringLength(500)]
    public string? SewingFeatures { get; set; }

    [Required]
    [Range(0.01, 99999999.99, ErrorMessage = "Некорректная стоимость заказа")]
    public decimal? TotalCost { get; set; }

    [Required]
    public DateTime? PlannedReadyDate { get; set; }
}