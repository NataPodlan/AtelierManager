namespace AtelierManager.API.DTOs;

public class ClientDto
{
    public int ClientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string? IndividualMeasurements { get; set; }
    public string Status { get; set; } = string.Empty;
}