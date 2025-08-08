using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class LicenseEndorsement : BaseEntity
{
    public string Name { get; set; } = string.Empty; // "ATPL", "CPL", "PPL", "IR", etc.
}