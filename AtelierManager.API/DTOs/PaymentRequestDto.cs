using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class PaymentRequestDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Required]
    [Range(0.01, 99999999.99)]
    public decimal? Amount { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string PaymentType { get; set; } = string.Empty;
}