using AviationLogbook.Application.DTOs;

namespace AviationLogbook.Application.Interfaces;

public interface IPilotService
{
    Task<IEnumerable<PilotDto>> GetAllPilotsAsync();
    Task<PilotDto?> GetPilotByIdAsync(Guid id);
    Task<PilotDto> CreatePilotAsync(CreatePilotDto createPilotDto);
    Task<PilotDto> UpdatePilotAsync(Guid id, UpdatePilotDto updatePilotDto);
    Task DeletePilotAsync(Guid id);
}