namespace AtelierManager.API.DTOs;

public class EmployeeDto
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PositionName { get; set; } = string.Empty;
}