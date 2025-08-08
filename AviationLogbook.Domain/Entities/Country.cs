using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Country : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public virtual ICollection<Airfield> Airfields { get; set; } = new List<Airfield>();
}