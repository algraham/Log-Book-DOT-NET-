using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Manufacturer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public virtual ICollection<Model> Models { get; set; } = new List<Model>();
}