using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;
using AviationLogbook.Domain.Entities;
using AviationLogbook.Domain.Interfaces;

namespace AviationLogbook.Application.Services;

public class AircraftService : IAircraftService
{
    private readonly IRepository<Airframe> _airframeRepository;
    private readonly IRepository<Model> _modelRepository;
    private readonly IRepository<Manufacturer> _manufacturerRepository;
    private readonly IRepository<Flight> _flightRepository;

    public AircraftService(
        IRepository<Airframe> airframeRepository,
        IRepository<Model> modelRepository,
        IRepository<Manufacturer> manufacturerRepository,
        IRepository<Flight> flightRepository)
    {
        _airframeRepository = airframeRepository;
        _modelRepository = modelRepository;
        _manufacturerRepository = manufacturerRepository;
        _flightRepository = flightRepository;
    }

    public async Task<IEnumerable<AirframeDto>> GetAllAirframesAsync()
    {
        var airframes = await _airframeRepository.GetAllAsync();
        var result = new List<AirframeDto>();

        foreach (var airframe in airframes.OrderBy(a => a.Registration))
        {
            result.Add(await MapToAirframeDtoAsync(airframe));
        }

        return result;
    }

    public async Task<AirframeDto?> GetAirframeByIdAsync(Guid id)
    {
        var airframe = await _airframeRepository.GetByIdAsync(id);
        if (airframe == null) return null;

        return await MapToAirframeDtoAsync(airframe);
    }

    public async Task<AirframeDto> CreateAirframeAsync(CreateAirframeDto createAirframeDto)
    {
        // Check if registration already exists
        var existingAirframe = await _airframeRepository.FirstOrDefaultAsync(a => a.Registration == createAirframeDto.Registration);
        if (existingAirframe != null)
        {
            throw new ArgumentException("An aircraft with this registration already exists");
        }

        var airframe = new Airframe
        {
            Registration = createAirframeDto.Registration,
            ModelId = createAirframeDto.ModelId,
            BasicWeight = createAirframeDto.BasicWeight,
            Notes = createAirframeDto.Notes,
            ExternalPhoto = createAirframeDto.ExternalPhoto,
            InstrumentPanel = createAirframeDto.InstrumentPanel
        };

        var createdAirframe = await _airframeRepository.AddAsync(airframe);
        return await MapToAirframeDtoAsync(createdAirframe);
    }

    public async Task<AirframeDto> UpdateAirframeAsync(Guid id, UpdateAirframeDto updateAirframeDto)
    {
        var airframe = await _airframeRepository.GetByIdAsync(id);
        if (airframe == null)
            throw new ArgumentException("Airframe not found", nameof(id));

        // Check if registration change conflicts with existing aircraft
        if (airframe.Registration != updateAirframeDto.Registration)
        {
            var existingAirframe = await _airframeRepository.FirstOrDefaultAsync(a => 
                a.Registration == updateAirframeDto.Registration && a.Id != id);
            if (existingAirframe != null)
            {
                throw new ArgumentException("An aircraft with this registration already exists");
            }
        }

        airframe.Registration = updateAirframeDto.Registration;
        airframe.ModelId = updateAirframeDto.ModelId;
        airframe.BasicWeight = updateAirframeDto.BasicWeight;
        airframe.Notes = updateAirframeDto.Notes;
        airframe.ExternalPhoto = updateAirframeDto.ExternalPhoto;
        airframe.InstrumentPanel = updateAirframeDto.InstrumentPanel;
        airframe.ModifiedOn = DateTime.UtcNow;

        var updatedAirframe = await _airframeRepository.UpdateAsync(airframe);
        return await MapToAirframeDtoAsync(updatedAirframe);
    }

    public async Task DeleteAirframeAsync(Guid id)
    {
        var airframe = await _airframeRepository.GetByIdAsync(id);
        if (airframe != null)
        {
            // Check if airframe is used in any flights
            var flightCount = await _flightRepository.CountAsync(f => f.RegistrationId == id);
            if (flightCount > 0)
            {
                throw new InvalidOperationException("Cannot delete aircraft that has flights associated with it");
            }

            await _airframeRepository.DeleteAsync(airframe);
        }
    }

    public async Task<IEnumerable<ModelDto>> GetAllModelsAsync()
    {
        var models = await _modelRepository.GetAllAsync();
        var result = new List<ModelDto>();

        foreach (var model in models.OrderBy(m => m.Name))
        {
            var manufacturerName = string.Empty;
            if (model.ManufacturerId.HasValue)
            {
                var manufacturer = await _manufacturerRepository.GetByIdAsync(model.ManufacturerId.Value);
                manufacturerName = manufacturer?.Name ?? "";
            }

            var airframeCount = await _airframeRepository.CountAsync(a => a.ModelId == model.Id);

            result.Add(new ModelDto
            {
                Id = model.Id,
                Name = model.Name,
                DisplayAs = model.DisplayAs,
                ManufacturerName = manufacturerName,
                Notes = model.Notes,
                AirframeCount = airframeCount
            });
        }

        return result;
    }

    public async Task<IEnumerable<ManufacturerDto>> GetAllManufacturersAsync()
    {
        var manufacturers = await _manufacturerRepository.GetAllAsync();
        var result = new List<ManufacturerDto>();

        foreach (var manufacturer in manufacturers.OrderBy(m => m.Name))
        {
            var modelCount = await _modelRepository.CountAsync(m => m.ManufacturerId == manufacturer.Id);
            var airframeCount = 0;

            // Count airframes through models
            var manufacturerModels = await _modelRepository.FindAsync(m => m.ManufacturerId == manufacturer.Id);
            foreach (var model in manufacturerModels)
            {
                airframeCount += await _airframeRepository.CountAsync(a => a.ModelId == model.Id);
            }

            result.Add(new ManufacturerDto
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                ModelCount = modelCount,
                AirframeCount = airframeCount
            });
        }

        return result;
    }

    private async Task<AirframeDto> MapToAirframeDtoAsync(Airframe airframe)
    {
        var modelName = string.Empty;
        var manufacturerName = string.Empty;

        if (airframe.ModelId.HasValue)
        {
            var model = await _modelRepository.GetByIdAsync(airframe.ModelId.Value);
            if (model != null)
            {
                modelName = model.DisplayAs.IsNullOrEmpty() ? model.Name : model.DisplayAs;
                
                if (model.ManufacturerId.HasValue)
                {
                    var manufacturer = await _manufacturerRepository.GetByIdAsync(model.ManufacturerId.Value);
                    manufacturerName = manufacturer?.Name ?? "";
                }
            }
        }

        var totalFlights = await _flightRepository.CountAsync(f => f.RegistrationId == airframe.Id);
        var flights = await _flightRepository.FindAsync(f => f.RegistrationId == airframe.Id);
        var totalHours = flights.Sum(f => f.TotalTime);

        return new AirframeDto
        {
            Id = airframe.Id,
            Registration = airframe.Registration,
            ModelName = modelName,
            ManufacturerName = manufacturerName,
            BasicWeight = airframe.BasicWeight,
            Notes = airframe.Notes,
            ExternalPhoto = airframe.ExternalPhoto,
            InstrumentPanel = airframe.InstrumentPanel,
            CreatedOn = airframe.CreatedOn,
            TotalFlights = totalFlights,
            TotalHours = totalHours
        };
    }
}

public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value)
    {
        return string.IsNullOrEmpty(value);
    }
}