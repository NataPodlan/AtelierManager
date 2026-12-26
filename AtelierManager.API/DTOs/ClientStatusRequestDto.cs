using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class ClientStatusRequestDto
{
    [Required(ErrorMessage = "Укажите статус клиента.")]
    [StringLength(20)]
    public string Status { get; set; } = string.Empty;
}