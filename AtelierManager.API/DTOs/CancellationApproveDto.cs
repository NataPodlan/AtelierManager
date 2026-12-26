using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class CancellationApproveDto
{
    [Required]
    [Range(0, 99999999.99)]
    public decimal? RefundAmount { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(300)]
    public string? Comment { get; set; }
}