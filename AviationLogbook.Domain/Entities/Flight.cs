using AviationLogbook.Domain.Common;
using AviationLogbook.Domain.Enums;

namespace AviationLogbook.Domain.Entities;

public class Flight : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public FlightType? Type { get; set; }
    
    public Guid? RegistrationId { get; set; }
    public virtual Airframe? Registration { get; set; }
    
    public Guid? FromId { get; set; }
    public virtual Airfield? From { get; set; }
    
    public Guid? ToId { get; set; }
    public virtual Airfield? To { get; set; }
    
    public DateTime? OffBlocks { get; set; }
    public DateTime? OnBlocks { get; set; }
    
    public int TotalTime { get; set; } // minutes
    public int TakeoffsDay { get; set; }
    public int TakeoffsNight { get; set; }
    public int LandingsDay { get; set; }
    public int LandingsNight { get; set; }
    
    public int PIC { get; set; } // Pilot in Command
    public int PICUS { get; set; } // PIC Under Supervision
    public int Copilot { get; set; }
    public int Dual { get; set; }
    public int Instructor { get; set; }
    public int Examiner { get; set; }
    
    public int Night { get; set; }
    public int IFR { get; set; } // Instrument Flight Rules
    public int IF { get; set; } // Instrument Flight
    public int IFSimulated { get; set; }
    public int XC { get; set; } // Cross Country
    public int Simulator { get; set; }
    
    public Guid? PICContactId { get; set; }
    public virtual Pilot? PICContact { get; set; }
    
    public Guid? CopilotContactId { get; set; }
    public virtual Pilot? CopilotContact { get; set; }
    
    public Guid? Pilot3ContactId { get; set; }
    public virtual Pilot? Pilot3Contact { get; set; }
    
    public bool MORFiled { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    public virtual ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
}