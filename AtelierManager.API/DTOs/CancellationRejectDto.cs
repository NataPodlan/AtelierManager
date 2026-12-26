using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class CancellationRejectDto
{
    [Required]
    [StringLength(300)]
    public string Comment { get; set; } = string.Empty;
}