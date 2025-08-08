using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class CrewComposition : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? Crew { get; set; }
}