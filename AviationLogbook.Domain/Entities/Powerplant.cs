using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Powerplant : BaseEntity
{
    public string TypeOfPowerplant { get; set; } = string.Empty;
}