using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class SimulatorSession : BaseEntity
{
    public string Subject { get; set; } = string.Empty;
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
    public int? ActualDurationMinutes { get; set; }
    public Guid? RegardingObjectId { get; set; }
    public string Resources { get; set; } = string.Empty;
    
    public Guid? SimulatorId { get; set; }
    public virtual Simulator? Simulator { get; set; }
}