using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class AirframeDocument : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public Guid? AirframeId { get; set; }
    public virtual Airframe? Airframe { get; set; }
}