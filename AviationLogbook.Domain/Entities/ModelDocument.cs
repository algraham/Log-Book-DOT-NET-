using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class ModelDocument : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public Guid? ModelId { get; set; }
    public virtual Model? Model { get; set; }
}