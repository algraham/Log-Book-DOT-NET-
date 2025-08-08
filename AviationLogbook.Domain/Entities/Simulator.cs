using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Simulator : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty; // "FFS Level D", "FNPT II", etc.
    
    public Guid? DifferenceOrTypeId { get; set; }
    public virtual Difference? DifferenceOrType { get; set; }
    
    public virtual ICollection<SimulatorSession> Sessions { get; set; } = new List<SimulatorSession>();
}