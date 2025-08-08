using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Model : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string DisplayAs { get; set; } = string.Empty;
    
    public Guid? ManufacturerId { get; set; }
    public virtual Manufacturer? Manufacturer { get; set; }
    
    public Guid? DifferenceId { get; set; }
    public virtual Difference? Difference { get; set; }
    
    public string Notes { get; set; } = string.Empty;
    
    public virtual ICollection<Airframe> Airframes { get; set; } = new List<Airframe>();
    public virtual ICollection<ModelDocument> Documents { get; set; } = new List<ModelDocument>();
}