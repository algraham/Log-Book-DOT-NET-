namespace AviationLogbook.Application.DTOs;

public class AirframeDto
{
    public Guid Id { get; set; }
    public string Registration { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string BasicWeight { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public byte[]? ExternalPhoto { get; set; }
    public byte[]? InstrumentPanel { get; set; }
    public DateTime CreatedOn { get; set; }
    public int TotalFlights { get; set; }
    public int TotalHours { get; set; }
}

public class CreateAirframeDto
{
    public string Registration { get; set; } = string.Empty;
    public Guid? ModelId { get; set; }
    public string BasicWeight { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public byte[]? ExternalPhoto { get; set; }
    public byte[]? InstrumentPanel { get; set; }
}

public class UpdateAirframeDto : CreateAirframeDto
{
}

public class ModelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayAs { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int AirframeCount { get; set; }
}

public class ManufacturerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ModelCount { get; set; }
    public int AirframeCount { get; set; }
}