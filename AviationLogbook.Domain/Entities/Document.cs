using AviationLogbook.Domain.Common;

namespace AviationLogbook.Domain.Entities;

public class Document : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public DateTime? ExpiryDate { get; set; }
}