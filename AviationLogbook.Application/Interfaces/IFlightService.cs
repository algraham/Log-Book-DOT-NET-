using AviationLogbook.Application.DTOs;

namespace AviationLogbook.Application.Interfaces;

public interface IFlightService
{
    Task<IEnumerable<FlightDto>> GetAllFlightsAsync();
    Task<FlightDto?> GetFlightByIdAsync(Guid id);
    Task<FlightDto> CreateFlightAsync(CreateFlightDto createFlightDto);
    Task<FlightDto> UpdateFlightAsync(Guid id, UpdateFlightDto updateFlightDto);
    Task DeleteFlightAsync(Guid id);
    Task<IEnumerable<FlightDto>> GetFlightsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<FlightSummaryDto> GetFlightSummaryAsync();
    Task<IEnumerable<FlightDto>> SearchFlightsAsync(string searchTerm);
}