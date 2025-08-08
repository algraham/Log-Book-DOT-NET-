using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Airframe : BaseEntity
{
    public string Registration { get; set; } = string.Empty;
    
    public Guid? ModelId { get; set; }
    public virtual Model? Model { get; set; }
    
    public string BasicWeight { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public byte[]? ExternalPhoto { get; set; }
    public byte[]? InstrumentPanel { get; set; }
    
    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
    public virtual ICollection<AirframeDocument> Documents { get; set; } = new List<AirframeDocument>();
}