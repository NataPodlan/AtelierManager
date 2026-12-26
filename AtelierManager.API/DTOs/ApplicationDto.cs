namespace AtelierManager.API.DTOs;

public class ApplicationDto : ApplicationListDto
{
    public string Requirements { get; set; } = string.Empty;
    public string? PreferredMaterial { get; set; }
    public string? PreferredColor { get; set; }
    public string? Sketch { get; set; }
    public string ClientStatus { get; set; } = string.Empty;
    public string? IndividualMeasurements { get; set; }
    public int? OrderId { get; set; }
}