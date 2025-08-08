using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Pilot : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    
    public virtual ICollection<Flight> FlightsAsPIC { get; set; } = new List<Flight>();
    public virtual ICollection<Flight> FlightsAsCopilot { get; set; } = new List<Flight>();
    public virtual ICollection<Flight> FlightsAsPilot3 { get; set; } = new List<Flight>();
    public virtual ICollection<LogbookGlobalSettings> GlobalSettings { get; set; } = new List<LogbookGlobalSettings>();
}