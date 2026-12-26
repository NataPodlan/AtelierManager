namespace AtelierManager.API.DTOs;

public class StageAssignmentDto
{
    public int AssignmentId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}