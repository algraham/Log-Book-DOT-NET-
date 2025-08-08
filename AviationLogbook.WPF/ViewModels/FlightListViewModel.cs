using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class FlightListViewModel : BaseViewModel
{
    private readonly IFlightService _flightService;
    private readonly IAircraftService _aircraftService;
    private readonly IPilotService _pilotService;

    private ObservableCollection<FlightDto> _flights = new();
    private FlightDto? _selectedFlight;
    private string _searchText = string.Empty;
    private DateTime _filterStartDate = DateTime.Today.AddDays(-30);
    private DateTime _filterEndDate = DateTime.Today;

    public FlightListViewModel(
        IFlightService flightService,
        IAircraftService aircraftService,
        IPilotService pilotService)
    {
        _flightService = flightService;
        _aircraftService = aircraftService;
        _pilotService = pilotService;
        
        Title = "Flights";
        
        // Initialize commands
        NewFlightCommand = new RelayCommand(NewFlight);
        EditFlightCommand = new RelayCommand(EditFlight, () => SelectedFlight != null);
        DeleteFlightCommand = new AsyncRelayCommand(DeleteFlightAsync, () => SelectedFlight != null);
        SearchCommand = new AsyncRelayCommand(SearchAsync);
        RefreshCommand = new AsyncRelayCommand(LoadFlightsAsync);
        
        LoadFlightsAsync();
    }

    public ObservableCollection<FlightDto> Flights
    {
        get => _flights;
        set => SetProperty(ref _flights, value);
    }

    public FlightDto? SelectedFlight
    {
        get => _selectedFlight;
        set
        {
            SetProperty(ref _selectedFlight, value);
            EditFlightCommand.NotifyCanExecuteChanged();
            DeleteFlightCommand.NotifyCanExecuteChanged();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public DateTime FilterStartDate
    {
        get => _filterStartDate;
        set => SetProperty(ref _filterStartDate, value);
    }

    public DateTime FilterEndDate
    {
        get => _filterEndDate;
        set => SetProperty(ref _filterEndDate, value);
    }

    public ICommand NewFlightCommand { get; }
    public RelayCommand EditFlightCommand { get; }
    public AsyncRelayCommand DeleteFlightCommand { get; }
    public AsyncRelayCommand SearchCommand { get; }
    public AsyncRelayCommand RefreshCommand { get; }

    private async Task LoadFlightsAsync()
    {
        IsBusy = true;

        try
        {
            var flights = await _flightService.GetAllFlightsAsync();
            
            Flights.Clear();
            foreach (var flight in flights)
            {
                Flights.Add(flight);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading flights: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void NewFlight()
    {
        var mainWindow = System.Windows.Application.Current.MainWindow;
        if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
        {
            mainViewModel.CurrentViewModel = new FlightEditViewModel(_flightService, _aircraftService, _pilotService);
        }
    }

    private void EditFlight()
    {
        if (SelectedFlight == null) return;

        var mainWindow = System.Windows.Application.Current.MainWindow;
        if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
        {
            var editViewModel = new FlightEditViewModel(_flightService, _aircraftService, _pilotService, SelectedFlight.Id);
            mainViewModel.CurrentViewModel = editViewModel;
        }
    }

    private async Task DeleteFlightAsync()
    {
        if (SelectedFlight == null) return;

        // In a real application, show a confirmation dialog
        var result = System.Windows.MessageBox.Show(
            $"Are you sure you want to delete flight {SelectedFlight.FlightNumber}?",
            "Confirm Delete",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

        if (result != System.Windows.MessageBoxResult.Yes)
            return;

        try
        {
            await _flightService.DeleteFlightAsync(SelectedFlight.Id);
            await LoadFlightsAsync();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                $"Error deleting flight: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    private async Task SearchAsync()
    {
        IsBusy = true;

        try
        {
            IEnumerable<FlightDto> flights;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                flights = await _flightService.SearchFlightsAsync(SearchText);
            }
            else
            {
                flights = await _flightService.GetFlightsByDateRangeAsync(FilterStartDate, FilterEndDate);
            }

            Flights.Clear();
            foreach (var flight in flights)
            {
                Flights.Add(flight);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error searching flights: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}