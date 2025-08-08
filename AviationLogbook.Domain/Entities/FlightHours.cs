using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class FlightHours : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int TotalHours { get; set; }
    public int PicHours { get; set; }
    public int CopilotHours { get; set; }
    public int NightHours { get; set; }
    public int IfrHours { get; set; }
}