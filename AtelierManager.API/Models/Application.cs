namespace AtelierManager.API.Models;

public class Application
{
    public int ApplicationId { get; set; }

    public int ClientId { get; set; }

    public int? ModelId { get; set; }

    public string Requirements { get; set; } = string.Empty;

    public string? PreferredMaterial { get; set; }

    public string? PreferredColor { get; set; }

    public string? Sketch { get; set; }

    public DateTime? DesiredDeadline { get; set; }
}