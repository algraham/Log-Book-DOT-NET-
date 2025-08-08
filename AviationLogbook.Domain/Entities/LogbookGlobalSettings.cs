using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class LogbookGlobalSettings : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public Guid? PilotId { get; set; }
    public virtual Pilot? Pilot { get; set; }
}