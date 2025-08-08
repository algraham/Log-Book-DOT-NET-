namespace AviationLogbook.Application.DTOs;

public class PilotDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public int TotalFlightsAsPIC { get; set; }
    public int TotalFlightsAsCopilot { get; set; }
    public int TotalHoursAsPIC { get; set; }
    public int TotalHoursAsCopilot { get; set; }
}

public class CreatePilotDto
{
    public string Name { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
}

public class UpdatePilotDto : CreatePilotDto
{
}

public class AirfieldDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IcaoCode { get; set; } = string.Empty;
    public string IataCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string DisplayName => $"{Name} ({IcaoCode})";
}