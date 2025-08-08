using AviationLogbook.Application.DTOs;

namespace AviationLogbook.Application.Interfaces;

public interface IAircraftService
{
    Task<IEnumerable<AirframeDto>> GetAllAirframesAsync();
    Task<AirframeDto?> GetAirframeByIdAsync(Guid id);
    Task<AirframeDto> CreateAirframeAsync(CreateAirframeDto createAirframeDto);
    Task<AirframeDto> UpdateAirframeAsync(Guid id, UpdateAirframeDto updateAirframeDto);
    Task DeleteAirframeAsync(Guid id);
    Task<IEnumerable<ModelDto>> GetAllModelsAsync();
    Task<IEnumerable<ManufacturerDto>> GetAllManufacturersAsync();
}