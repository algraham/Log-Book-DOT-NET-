using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Difference : BaseEntity
{
    public string Name { get; set; } = string.Empty; // "B737-800", "A320", etc.
    
    public virtual ICollection<Model> Models { get; set; } = new List<Model>();
    public virtual ICollection<Simulator> Simulators { get; set; } = new List<Simulator>();
}