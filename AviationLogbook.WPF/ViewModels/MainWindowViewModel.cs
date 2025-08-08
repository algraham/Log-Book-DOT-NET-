using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private BaseViewModel _currentViewModel;
    private readonly IFlightService _flightService;
    private readonly IAircraftService _aircraftService;
    private readonly IPilotService _pilotService;

    public MainWindowViewModel(
        IFlightService flightService,
        IAircraftService aircraftService,
        IPilotService pilotService)
    {
        _flightService = flightService;
        _aircraftService = aircraftService;
        _pilotService = pilotService;
        
        Title = "Aviation Logbook";
        
        // Initialize with Dashboard
        _currentViewModel = new DashboardViewModel(_flightService, _aircraftService, _pilotService);
        
        // Initialize commands
        ShowDashboardCommand = new RelayCommand(ShowDashboard);
        ShowFlightsCommand = new RelayCommand(ShowFlights);
        ShowAircraftCommand = new RelayCommand(ShowAircraft);
        ShowPilotsCommand = new RelayCommand(ShowPilots);
        ShowReportsCommand = new RelayCommand(ShowReports);
        NewFlightCommand = new RelayCommand(NewFlight);
        ExitCommand = new RelayCommand(Exit);
    }

    public BaseViewModel CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    // Navigation Commands
    public ICommand ShowDashboardCommand { get; }
    public ICommand ShowFlightsCommand { get; }
    public ICommand ShowAircraftCommand { get; }
    public ICommand ShowPilotsCommand { get; }
    public ICommand ShowReportsCommand { get; }
    public ICommand NewFlightCommand { get; }
    public ICommand ExitCommand { get; }

    private void ShowDashboard()
    {
        CurrentViewModel = new DashboardViewModel(_flightService, _aircraftService, _pilotService);
    }

    private void ShowFlights()
    {
        CurrentViewModel = new FlightListViewModel(_flightService, _aircraftService, _pilotService);
    }

    private void ShowAircraft()
    {
        CurrentViewModel = new AircraftListViewModel(_aircraftService);
    }

    private void ShowPilots()
    {
        CurrentViewModel = new PilotListViewModel(_pilotService);
    }

    private void ShowReports()
    {
        CurrentViewModel = new ReportsViewModel(_flightService);
    }

    private void NewFlight()
    {
        CurrentViewModel = new FlightEditViewModel(_flightService, _aircraftService, _pilotService);
    }

    private static void Exit()
    {
        System.Windows.Application.Current.Shutdown();
    }
}