using Microsoft.EntityFrameworkCore;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;
using AviationLogbook.Domain.Entities;
using AviationLogbook.Domain.Interfaces;
using AviationLogbook.Domain.Enums;

namespace AviationLogbook.Application.Services;

public class FlightService : IFlightService
{
    private readonly IRepository<Flight> _flightRepository;
    private readonly IRepository<Airframe> _airframeRepository;
    private readonly IRepository<Airfield> _airfieldRepository;
    private readonly IRepository<Pilot> _pilotRepository;

    public FlightService(
        IRepository<Flight> flightRepository,
        IRepository<Airframe> airframeRepository,
        IRepository<Airfield> airfieldRepository,
        IRepository<Pilot> pilotRepository)
    {
        _flightRepository = flightRepository;
        _airframeRepository = airframeRepository;
        _airfieldRepository = airfieldRepository;
        _pilotRepository = pilotRepository;
    }

    public async Task<IEnumerable<FlightDto>> GetAllFlightsAsync()
    {
        var flights = await _flightRepository.GetAllAsync();
        var result = new List<FlightDto>();

        foreach (var flight in flights.OrderByDescending(f => f.OffBlocks))
        {
            result.Add(await MapToFlightDtoAsync(flight));
        }

        return result;
    }

    public async Task<FlightDto?> GetFlightByIdAsync(Guid id)
    {
        var flight = await _flightRepository.GetByIdAsync(id);
        if (flight == null) return null;

        return await MapToFlightDtoAsync(flight);
    }

    public async Task<FlightDto> CreateFlightAsync(CreateFlightDto createFlightDto)
    {
        var flight = new Flight
        {
            Name = createFlightDto.Name,
            FlightNumber = createFlightDto.FlightNumber,
            Type = (FlightType?)createFlightDto.Type,
            RegistrationId = createFlightDto.RegistrationId,
            FromId = createFlightDto.FromId,
            ToId = createFlightDto.ToId,
            OffBlocks = createFlightDto.OffBlocks,
            OnBlocks = createFlightDto.OnBlocks,
            TotalTime = CalculateTotalTime(createFlightDto.OffBlocks, createFlightDto.OnBlocks, createFlightDto.TotalTime),
            TakeoffsDay = createFlightDto.TakeoffsDay,
            TakeoffsNight = createFlightDto.TakeoffsNight,
            LandingsDay = createFlightDto.LandingsDay,
            LandingsNight = createFlightDto.LandingsNight,
            PIC = createFlightDto.PIC,
            PICUS = createFlightDto.PICUS,
            Copilot = createFlightDto.Copilot,
            Dual = createFlightDto.Dual,
            Instructor = createFlightDto.Instructor,
            Examiner = createFlightDto.Examiner,
            Night = createFlightDto.Night,
            IFR = createFlightDto.IFR,
            IF = createFlightDto.IF,
            IFSimulated = createFlightDto.IFSimulated,
            XC = createFlightDto.XC,
            Simulator = createFlightDto.Simulator,
            PICContactId = createFlightDto.PICContactId,
            CopilotContactId = createFlightDto.CopilotContactId,
            Pilot3ContactId = createFlightDto.Pilot3ContactId,
            MORFiled = createFlightDto.MORFiled,
            Notes = createFlightDto.Notes
        };

        ValidateFlight(flight);
        var createdFlight = await _flightRepository.AddAsync(flight);
        return await MapToFlightDtoAsync(createdFlight);
    }

    public async Task<FlightDto> UpdateFlightAsync(Guid id, UpdateFlightDto updateFlightDto)
    {
        var flight = await _flightRepository.GetByIdAsync(id);
        if (flight == null)
            throw new ArgumentException("Flight not found", nameof(id));

        flight.Name = updateFlightDto.Name;
        flight.FlightNumber = updateFlightDto.FlightNumber;
        flight.Type = (FlightType?)updateFlightDto.Type;
        flight.RegistrationId = updateFlightDto.RegistrationId;
        flight.FromId = updateFlightDto.FromId;
        flight.ToId = updateFlightDto.ToId;
        flight.OffBlocks = updateFlightDto.OffBlocks;
        flight.OnBlocks = updateFlightDto.OnBlocks;
        flight.TotalTime = CalculateTotalTime(updateFlightDto.OffBlocks, updateFlightDto.OnBlocks, updateFlightDto.TotalTime);
        flight.TakeoffsDay = updateFlightDto.TakeoffsDay;
        flight.TakeoffsNight = updateFlightDto.TakeoffsNight;
        flight.LandingsDay = updateFlightDto.LandingsDay;
        flight.LandingsNight = updateFlightDto.LandingsNight;
        flight.PIC = updateFlightDto.PIC;
        flight.PICUS = updateFlightDto.PICUS;
        flight.Copilot = updateFlightDto.Copilot;
        flight.Dual = updateFlightDto.Dual;
        flight.Instructor = updateFlightDto.Instructor;
        flight.Examiner = updateFlightDto.Examiner;
        flight.Night = updateFlightDto.Night;
        flight.IFR = updateFlightDto.IFR;
        flight.IF = updateFlightDto.IF;
        flight.IFSimulated = updateFlightDto.IFSimulated;
        flight.XC = updateFlightDto.XC;
        flight.Simulator = updateFlightDto.Simulator;
        flight.PICContactId = updateFlightDto.PICContactId;
        flight.CopilotContactId = updateFlightDto.CopilotContactId;
        flight.Pilot3ContactId = updateFlightDto.Pilot3ContactId;
        flight.MORFiled = updateFlightDto.MORFiled;
        flight.Notes = updateFlightDto.Notes;
        flight.ModifiedOn = DateTime.UtcNow;

        ValidateFlight(flight);
        var updatedFlight = await _flightRepository.UpdateAsync(flight);
        return await MapToFlightDtoAsync(updatedFlight);
    }

    public async Task DeleteFlightAsync(Guid id)
    {
        var flight = await _flightRepository.GetByIdAsync(id);
        if (flight != null)
        {
            await _flightRepository.DeleteAsync(flight);
        }
    }

    public async Task<IEnumerable<FlightDto>> GetFlightsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var flights = await _flightRepository.FindAsync(f => 
            f.OffBlocks >= startDate && f.OffBlocks <= endDate);
        
        var result = new List<FlightDto>();
        foreach (var flight in flights.OrderByDescending(f => f.OffBlocks))
        {
            result.Add(await MapToFlightDtoAsync(flight));
        }

        return result;
    }

    public async Task<FlightSummaryDto> GetFlightSummaryAsync()
    {
        var flights = await _flightRepository.GetAllAsync();
        var flightList = flights.ToList();

        var now = DateTime.UtcNow;
        var thirtyDaysAgo = now.AddDays(-30);
        var ninetyDaysAgo = now.AddDays(-90);

        return new FlightSummaryDto
        {
            TotalFlights = flightList.Count,
            TotalHours = flightList.Sum(f => f.TotalTime),
            PICHours = flightList.Sum(f => f.PIC),
            CopilotHours = flightList.Sum(f => f.Copilot),
            NightHours = flightList.Sum(f => f.Night),
            IFRHours = flightList.Sum(f => f.IFR),
            CrossCountryHours = flightList.Sum(f => f.XC),
            Last30Days = flightList.Count(f => f.OffBlocks >= thirtyDaysAgo),
            Last90Days = flightList.Count(f => f.OffBlocks >= ninetyDaysAgo),
            LastFlight = flightList.Where(f => f.OffBlocks.HasValue)
                                  .OrderByDescending(f => f.OffBlocks)
                                  .FirstOrDefault()?.OffBlocks
        };
    }

    public async Task<IEnumerable<FlightDto>> SearchFlightsAsync(string searchTerm)
    {
        var flights = await _flightRepository.FindAsync(f => 
            f.FlightNumber.Contains(searchTerm) || 
            f.Name.Contains(searchTerm) ||
            f.Notes.Contains(searchTerm));

        var result = new List<FlightDto>();
        foreach (var flight in flights.OrderByDescending(f => f.OffBlocks))
        {
            result.Add(await MapToFlightDtoAsync(flight));
        }

        return result;
    }

    private async Task<FlightDto> MapToFlightDtoAsync(Flight flight)
    {
        var registration = string.Empty;
        var fromName = string.Empty;
        var fromCode = string.Empty;
        var toName = string.Empty;
        var toCode = string.Empty;
        var picName = string.Empty;
        var copilotName = string.Empty;

        if (flight.RegistrationId.HasValue)
        {
            var airframe = await _airframeRepository.GetByIdAsync(flight.RegistrationId.Value);
            registration = airframe?.Registration ?? "";
        }

        if (flight.FromId.HasValue)
        {
            var fromAirfield = await _airfieldRepository.GetByIdAsync(flight.FromId.Value);
            if (fromAirfield != null)
            {
                fromName = fromAirfield.Name;
                fromCode = fromAirfield.IcaoCode;
            }
        }

        if (flight.ToId.HasValue)
        {
            var toAirfield = await _airfieldRepository.GetByIdAsync(flight.ToId.Value);
            if (toAirfield != null)
            {
                toName = toAirfield.Name;
                toCode = toAirfield.IcaoCode;
            }
        }

        if (flight.PICContactId.HasValue)
        {
            var picPilot = await _pilotRepository.GetByIdAsync(flight.PICContactId.Value);
            picName = picPilot?.Name ?? "";
        }

        if (flight.CopilotContactId.HasValue)
        {
            var copilotPilot = await _pilotRepository.GetByIdAsync(flight.CopilotContactId.Value);
            copilotName = copilotPilot?.Name ?? "";
        }

        return new FlightDto
        {
            Id = flight.Id,
            Name = flight.Name,
            FlightNumber = flight.FlightNumber,
            Type = (int?)flight.Type,
            Registration = registration,
            From = fromName,
            FromCode = fromCode,
            To = toName,
            ToCode = toCode,
            OffBlocks = flight.OffBlocks,
            OnBlocks = flight.OnBlocks,
            TotalTime = flight.TotalTime,
            TakeoffsDay = flight.TakeoffsDay,
            TakeoffsNight = flight.TakeoffsNight,
            LandingsDay = flight.LandingsDay,
            LandingsNight = flight.LandingsNight,
            PIC = flight.PIC,
            PICUS = flight.PICUS,
            Copilot = flight.Copilot,
            Dual = flight.Dual,
            Instructor = flight.Instructor,
            Examiner = flight.Examiner,
            Night = flight.Night,
            IFR = flight.IFR,
            IF = flight.IF,
            IFSimulated = flight.IFSimulated,
            XC = flight.XC,
            Simulator = flight.Simulator,
            PICName = picName,
            CopilotName = copilotName,
            MORFiled = flight.MORFiled,
            Notes = flight.Notes,
            CreatedOn = flight.CreatedOn,
            ModifiedOn = flight.ModifiedOn
        };
    }

    private static int CalculateTotalTime(DateTime? offBlocks, DateTime? onBlocks, int providedTotalTime)
    {
        if (offBlocks.HasValue && onBlocks.HasValue)
        {
            var calculatedTime = (int)(onBlocks.Value - offBlocks.Value).TotalMinutes;
            return calculatedTime > 0 ? calculatedTime : providedTotalTime;
        }
        return providedTotalTime;
    }

    private static void ValidateFlight(Flight flight)
    {
        if (flight.OffBlocks.HasValue && flight.OnBlocks.HasValue && flight.OnBlocks <= flight.OffBlocks)
        {
            throw new ArgumentException("On blocks time must be after off blocks time");
        }

        var timeCategories = flight.PIC + flight.PICUS + flight.Copilot + flight.Dual + flight.Instructor;
        if (timeCategories > flight.TotalTime)
        {
            throw new ArgumentException("Sum of time categories cannot exceed total flight time");
        }

        if (flight.Night > flight.TotalTime)
        {
            throw new ArgumentException("Night time cannot exceed total flight time");
        }

        if (flight.IFR > flight.TotalTime)
        {
            throw new ArgumentException("IFR time cannot exceed total flight time");
        }
    }
}