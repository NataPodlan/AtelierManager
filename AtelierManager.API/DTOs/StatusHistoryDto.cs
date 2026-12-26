namespace AtelierManager.API.DTOs;

public class StatusHistoryDto
{
    public int HistoryId { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime ChangeDate { get; set; }
    public string? Comment { get; set; }
    public int? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
}