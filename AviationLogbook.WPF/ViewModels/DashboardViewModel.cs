using System.Collections.ObjectModel;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IFlightService _flightService;
    private readonly IAircraftService _aircraftService;
    private readonly IPilotService _pilotService;

    private FlightSummaryDto _flightSummary = new();
    private ObservableCollection<FlightDto> _recentFlights = new();
    private ObservableCollection<string> _currencyWarnings = new();

    public DashboardViewModel(
        IFlightService flightService,
        IAircraftService aircraftService,
        IPilotService pilotService)
    {
        _flightService = flightService;
        _aircraftService = aircraftService;
        _pilotService = pilotService;
        
        Title = "Dashboard";
        LoadDataAsync();
    }

    public FlightSummaryDto FlightSummary
    {
        get => _flightSummary;
        set => SetProperty(ref _flightSummary, value);
    }

    public ObservableCollection<FlightDto> RecentFlights
    {
        get => _recentFlights;
        set => SetProperty(ref _recentFlights, value);
    }

    public ObservableCollection<string> CurrencyWarnings
    {
        get => _currencyWarnings;
        set => SetProperty(ref _currencyWarnings, value);
    }

    private async Task LoadDataAsync()
    {
        IsBusy = true;

        try
        {
            // Load flight summary
            FlightSummary = await _flightService.GetFlightSummaryAsync();

            // Load recent flights (last 10)
            var allFlights = await _flightService.GetAllFlightsAsync();
            var recentFlights = allFlights.Take(10).ToList();
            
            RecentFlights.Clear();
            foreach (var flight in recentFlights)
            {
                RecentFlights.Add(flight);
            }

            // Calculate currency warnings
            await CalculateCurrencyWarningsAsync(allFlights);
        }
        catch (Exception ex)
        {
            // Log error or show message
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CalculateCurrencyWarningsAsync(IEnumerable<FlightDto> flights)
    {
        var warnings = new List<string>();
        var now = DateTime.UtcNow;
        var ninetyDaysAgo = now.AddDays(-90);
        var sixMonthsAgo = now.AddMonths(-6);

        var recentFlights = flights.Where(f => f.OffBlocks >= ninetyDaysAgo).ToList();
        
        // 90-day currency (3 takeoffs and landings)
        var totalTakeoffs = recentFlights.Sum(f => f.TakeoffsDay + f.TakeoffsNight);
        var totalLandings = recentFlights.Sum(f => f.LandingsDay + f.LandingsNight);
        
        if (totalTakeoffs < 3 || totalLandings < 3)
        {
            warnings.Add("90-day currency: Need 3 takeoffs and 3 landings");
        }

        // Night currency
        var nightTakeoffs = recentFlights.Sum(f => f.TakeoffsNight);
        var nightLandings = recentFlights.Sum(f => f.LandingsNight);
        
        if (nightTakeoffs < 3 || nightLandings < 3)
        {
            warnings.Add("Night currency: Need 3 night takeoffs and 3 night landings in 90 days");
        }

        // IFR currency (6 approaches in 6 months)
        var recentIFRFlights = flights.Where(f => f.OffBlocks >= sixMonthsAgo && f.IF > 0).ToList();
        var totalApproaches = recentIFRFlights.Count; // Simplified - assume 1 approach per IFR flight
        
        if (totalApproaches < 6)
        {
            warnings.Add("IFR currency: Need 6 approaches in 6 months");
        }

        CurrencyWarnings.Clear();
        foreach (var warning in warnings)
        {
            CurrencyWarnings.Add(warning);
        }

        if (!warnings.Any())
        {
            CurrencyWarnings.Add("All currency requirements current");
        }
    }
}