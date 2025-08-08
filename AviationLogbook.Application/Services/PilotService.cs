using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;
using AviationLogbook.Domain.Entities;
using AviationLogbook.Domain.Interfaces;

namespace AviationLogbook.Application.Services;

public class PilotService : IPilotService
{
    private readonly IRepository<Pilot> _pilotRepository;
    private readonly IRepository<Flight> _flightRepository;

    public PilotService(
        IRepository<Pilot> pilotRepository,
        IRepository<Flight> flightRepository)
    {
        _pilotRepository = pilotRepository;
        _flightRepository = flightRepository;
    }

    public async Task<IEnumerable<PilotDto>> GetAllPilotsAsync()
    {
        var pilots = await _pilotRepository.GetAllAsync();
        var result = new List<PilotDto>();

        foreach (var pilot in pilots.OrderBy(p => p.Name))
        {
            result.Add(await MapToPilotDtoAsync(pilot));
        }

        return result;
    }

    public async Task<PilotDto?> GetPilotByIdAsync(Guid id)
    {
        var pilot = await _pilotRepository.GetByIdAsync(id);
        if (pilot == null) return null;

        return await MapToPilotDtoAsync(pilot);
    }

    public async Task<PilotDto> CreatePilotAsync(CreatePilotDto createPilotDto)
    {
        // Check if email already exists (if provided)
        if (!string.IsNullOrEmpty(createPilotDto.EmailAddress))
        {
            var existingPilot = await _pilotRepository.FirstOrDefaultAsync(p => p.EmailAddress == createPilotDto.EmailAddress);
            if (existingPilot != null)
            {
                throw new ArgumentException("A pilot with this email address already exists");
            }
        }

        var pilot = new Pilot
        {
            Name = createPilotDto.Name,
            FirstName = createPilotDto.FirstName,
            LastName = createPilotDto.LastName,
            EmailAddress = createPilotDto.EmailAddress
        };

        var createdPilot = await _pilotRepository.AddAsync(pilot);
        return await MapToPilotDtoAsync(createdPilot);
    }

    public async Task<PilotDto> UpdatePilotAsync(Guid id, UpdatePilotDto updatePilotDto)
    {
        var pilot = await _pilotRepository.GetByIdAsync(id);
        if (pilot == null)
            throw new ArgumentException("Pilot not found", nameof(id));

        // Check if email change conflicts with existing pilot
        if (!string.IsNullOrEmpty(updatePilotDto.EmailAddress) && pilot.EmailAddress != updatePilotDto.EmailAddress)
        {
            var existingPilot = await _pilotRepository.FirstOrDefaultAsync(p => 
                p.EmailAddress == updatePilotDto.EmailAddress && p.Id != id);
            if (existingPilot != null)
            {
                throw new ArgumentException("A pilot with this email address already exists");
            }
        }

        pilot.Name = updatePilotDto.Name;
        pilot.FirstName = updatePilotDto.FirstName;
        pilot.LastName = updatePilotDto.LastName;
        pilot.EmailAddress = updatePilotDto.EmailAddress;
        pilot.ModifiedOn = DateTime.UtcNow;

        var updatedPilot = await _pilotRepository.UpdateAsync(pilot);
        return await MapToPilotDtoAsync(updatedPilot);
    }

    public async Task DeletePilotAsync(Guid id)
    {
        var pilot = await _pilotRepository.GetByIdAsync(id);
        if (pilot != null)
        {
            // Check if pilot is referenced in any flights
            var flightCount = await _flightRepository.CountAsync(f => 
                f.PICContactId == id || f.CopilotContactId == id || f.Pilot3ContactId == id);
            
            if (flightCount > 0)
            {
                throw new InvalidOperationException("Cannot delete pilot that is referenced in flights");
            }

            await _pilotRepository.DeleteAsync(pilot);
        }
    }

    private async Task<PilotDto> MapToPilotDtoAsync(Pilot pilot)
    {
        var flightsAsPIC = await _flightRepository.FindAsync(f => f.PICContactId == pilot.Id);
        var flightsAsCopilot = await _flightRepository.FindAsync(f => f.CopilotContactId == pilot.Id);
        
        var totalFlightsAsPIC = flightsAsPIC.Count();
        var totalFlightsAsCopilot = flightsAsCopilot.Count();
        var totalHoursAsPIC = flightsAsPIC.Sum(f => f.PIC);
        var totalHoursAsCopilot = flightsAsCopilot.Sum(f => f.Copilot);

        return new PilotDto
        {
            Id = pilot.Id,
            Name = pilot.Name,
            FirstName = pilot.FirstName,
            LastName = pilot.LastName,
            EmailAddress = pilot.EmailAddress,
            CreatedOn = pilot.CreatedOn,
            TotalFlightsAsPIC = totalFlightsAsPIC,
            TotalFlightsAsCopilot = totalFlightsAsCopilot,
            TotalHoursAsPIC = totalHoursAsPIC,
            TotalHoursAsCopilot = totalHoursAsCopilot
        };
    }
}