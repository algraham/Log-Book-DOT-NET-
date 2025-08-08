using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Passenger : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public Guid? FlightId { get; set; }
    public virtual Flight? Flight { get; set; }
}