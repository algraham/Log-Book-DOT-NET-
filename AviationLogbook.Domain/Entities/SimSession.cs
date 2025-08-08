using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class SimSession : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public byte[]? ReportFile { get; set; }
}