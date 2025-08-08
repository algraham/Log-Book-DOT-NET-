using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Airfield : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string IcaoCode { get; set; } = string.Empty;
    public string IataCode { get; set; } = string.Empty;
    
    public Guid? CountryId { get; set; }
    public virtual Country? Country { get; set; }
    
    public virtual ICollection<Flight> FlightsFrom { get; set; } = new List<Flight>();
    public virtual ICollection<Flight> FlightsTo { get; set; } = new List<Flight>();
}