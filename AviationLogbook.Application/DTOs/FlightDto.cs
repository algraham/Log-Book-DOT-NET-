namespace AviationLogbook.Application.DTOs;

public class FlightDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public int? Type { get; set; }
    public string Registration { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string FromCode { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string ToCode { get; set; } = string.Empty;
    public DateTime? OffBlocks { get; set; }
    public DateTime? OnBlocks { get; set; }
    public int TotalTime { get; set; }
    public int TakeoffsDay { get; set; }
    public int TakeoffsNight { get; set; }
    public int LandingsDay { get; set; }
    public int LandingsNight { get; set; }
    public int PIC { get; set; }
    public int PICUS { get; set; }
    public int Copilot { get; set; }
    public int Dual { get; set; }
    public int Instructor { get; set; }
    public int Examiner { get; set; }
    public int Night { get; set; }
    public int IFR { get; set; }
    public int IF { get; set; }
    public int IFSimulated { get; set; }
    public int XC { get; set; }
    public int Simulator { get; set; }
    public string PICName { get; set; } = string.Empty;
    public string CopilotName { get; set; } = string.Empty;
    public bool MORFiled { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    
    // Calculated properties
    public string TotalTimeFormatted => $"{TotalTime / 60}:{TotalTime % 60:D2}";
    public string FlightDate => OffBlocks?.ToString("yyyy-MM-dd") ?? "";
}

public class CreateFlightDto
{
    public string Name { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public int? Type { get; set; }
    public Guid? RegistrationId { get; set; }
    public Guid? FromId { get; set; }
    public Guid? ToId { get; set; }
    public DateTime? OffBlocks { get; set; }
    public DateTime? OnBlocks { get; set; }
    public int TotalTime { get; set; }
    public int TakeoffsDay { get; set; }
    public int TakeoffsNight { get; set; }
    public int LandingsDay { get; set; }
    public int LandingsNight { get; set; }
    public int PIC { get; set; }
    public int PICUS { get; set; }
    public int Copilot { get; set; }
    public int Dual { get; set; }
    public int Instructor { get; set; }
    public int Examiner { get; set; }
    public int Night { get; set; }
    public int IFR { get; set; }
    public int IF { get; set; }
    public int IFSimulated { get; set; }
    public int XC { get; set; }
    public int Simulator { get; set; }
    public Guid? PICContactId { get; set; }
    public Guid? CopilotContactId { get; set; }
    public Guid? Pilot3ContactId { get; set; }
    public bool MORFiled { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class UpdateFlightDto : CreateFlightDto
{
}

public class FlightSummaryDto
{
    public int TotalFlights { get; set; }
    public int TotalHours { get; set; }
    public int PICHours { get; set; }
    public int CopilotHours { get; set; }
    public int NightHours { get; set; }
    public int IFRHours { get; set; }
    public int CrossCountryHours { get; set; }
    public int Last30Days { get; set; }
    public int Last90Days { get; set; }
    public DateTime? LastFlight { get; set; }
}