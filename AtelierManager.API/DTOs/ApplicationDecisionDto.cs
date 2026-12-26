using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.DTOs;

public class ApplicationDecisionDto
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [StringLength(300)]
    public string? Comment { get; set; }
}