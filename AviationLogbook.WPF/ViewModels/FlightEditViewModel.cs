using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class FlightEditViewModel : BaseViewModel
{
    private readonly IFlightService _flightService;
    private readonly IAircraftService _aircraftService;
    private readonly IPilotService _pilotService;
    private readonly Guid? _flightId;

    private string _name = string.Empty;
    private string _flightNumber = string.Empty;
    private int? _type;
    private AirframeDto? _selectedAircraft;
    private AirfieldDto? _selectedFrom;
    private AirfieldDto? _selectedTo;
    private DateTime? _offBlocks;
    private DateTime? _onBlocks;
    private int _totalTime;
    private int _takeoffsDay;
    private int _takeoffsNight;
    private int _landingsDay;
    private int _landingsNight;
    private int _pic;
    private int _picus;
    private int _copilot;
    private int _dual;
    private int _instructor;
    private int _examiner;
    private int _night;
    private int _ifr;
    private int _instrumentFlight;
    private int _ifSimulated;
    private int _crossCountry;
    private int _simulator;
    private PilotDto? _selectedPIC;
    private PilotDto? _selectedCopilot;
    private PilotDto? _selectedPilot3;
    private bool _morFiled;
    private string _notes = string.Empty;

    private ObservableCollection<AirframeDto> _availableAircraft = new();
    private ObservableCollection<AirfieldDto> _availableAirfields = new();
    private ObservableCollection<PilotDto> _availablePilots = new();

    public FlightEditViewModel(
        IFlightService flightService,
        IAircraftService aircraftService,
        IPilotService pilotService,
        Guid? flightId = null)
    {
        _flightService = flightService;
        _aircraftService = aircraftService;
        _pilotService = pilotService;
        _flightId = flightId;

        Title = flightId.HasValue ? "Edit Flight" : "New Flight";

        // Initialize commands
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        CancelCommand = new RelayCommand(Cancel);
        CalculateTotalTimeCommand = new RelayCommand(CalculateTotalTime);

        LoadDataAsync();
    }

    // Properties
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string FlightNumber
    {
        get => _flightNumber;
        set => SetProperty(ref _flightNumber, value);
    }

    public int? Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    public AirframeDto? SelectedAircraft
    {
        get => _selectedAircraft;
        set => SetProperty(ref _selectedAircraft, value);
    }

    public AirfieldDto? SelectedFrom
    {
        get => _selectedFrom;
        set => SetProperty(ref _selectedFrom, value);
    }

    public AirfieldDto? SelectedTo
    {
        get => _selectedTo;
        set => SetProperty(ref _selectedTo, value);
    }

    public DateTime? OffBlocks
    {
        get => _offBlocks;
        set
        {
            SetProperty(ref _offBlocks, value);
            CalculateTotalTime();
        }
    }

    public DateTime? OnBlocks
    {
        get => _onBlocks;
        set
        {
            SetProperty(ref _onBlocks, value);
            CalculateTotalTime();
        }
    }

    public int TotalTime
    {
        get => _totalTime;
        set => SetProperty(ref _totalTime, value);
    }

    public int TakeoffsDay
    {
        get => _takeoffsDay;
        set => SetProperty(ref _takeoffsDay, value);
    }

    public int TakeoffsNight
    {
        get => _takeoffsNight;
        set => SetProperty(ref _takeoffsNight, value);
    }

    public int LandingsDay
    {
        get => _landingsDay;
        set => SetProperty(ref _landingsDay, value);
    }

    public int LandingsNight
    {
        get => _landingsNight;
        set => SetProperty(ref _landingsNight, value);
    }

    public int PIC
    {
        get => _pic;
        set => SetProperty(ref _pic, value);
    }

    public int PICUS
    {
        get => _picus;
        set => SetProperty(ref _picus, value);
    }

    public int Copilot
    {
        get => _copilot;
        set => SetProperty(ref _copilot, value);
    }

    public int Dual
    {
        get => _dual;
        set => SetProperty(ref _dual, value);
    }

    public int Instructor
    {
        get => _instructor;
        set => SetProperty(ref _instructor, value);
    }

    public int Examiner
    {
        get => _examiner;
        set => SetProperty(ref _examiner, value);
    }

    public int Night
    {
        get => _night;
        set => SetProperty(ref _night, value);
    }

    public int IFR
    {
        get => _ifr;
        set => SetProperty(ref _ifr, value);
    }

    public int InstrumentFlight
    {
        get => _instrumentFlight;
        set => SetProperty(ref _instrumentFlight, value);
    }

    public int IFSimulated
    {
        get => _ifSimulated;
        set => SetProperty(ref _ifSimulated, value);
    }

    public int CrossCountry
    {
        get => _crossCountry;
        set => SetProperty(ref _crossCountry, value);
    }

    public int Simulator
    {
        get => _simulator;
        set => SetProperty(ref _simulator, value);
    }

    public PilotDto? SelectedPIC
    {
        get => _selectedPIC;
        set => SetProperty(ref _selectedPIC, value);
    }

    public PilotDto? SelectedCopilot
    {
        get => _selectedCopilot;
        set => SetProperty(ref _selectedCopilot, value);
    }

    public PilotDto? SelectedPilot3
    {
        get => _selectedPilot3;
        set => SetProperty(ref _selectedPilot3, value);
    }

    public bool MORFiled
    {
        get => _morFiled;
        set => SetProperty(ref _morFiled, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public ObservableCollection<AirframeDto> AvailableAircraft
    {
        get => _availableAircraft;
        set => SetProperty(ref _availableAircraft, value);
    }

    public ObservableCollection<AirfieldDto> AvailableAirfields
    {
        get => _availableAirfields;
        set => SetProperty(ref _availableAirfields, value);
    }

    public ObservableCollection<PilotDto> AvailablePilots
    {
        get => _availablePilots;
        set => SetProperty(ref _availablePilots, value);
    }

    // Commands
    public AsyncRelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand CalculateTotalTimeCommand { get; }

    private async Task LoadDataAsync()
    {
        IsBusy = true;

        try
        {
            // Load dropdown data
            var aircraft = await _aircraftService.GetAllAirframesAsync();
            var pilots = await _pilotService.GetAllPilotsAsync();

            AvailableAircraft.Clear();
            foreach (var airframe in aircraft)
            {
                AvailableAircraft.Add(airframe);
            }

            AvailablePilots.Clear();
            foreach (var pilot in pilots)
            {
                AvailablePilots.Add(pilot);
            }

            // TODO: Load airfields when that service is implemented
            // For now, create some sample data
            AvailableAirfields.Clear();
            AvailableAirfields.Add(new AirfieldDto { Id = Guid.NewGuid(), Name = "Los Angeles International", IcaoCode = "KLAX", IataCode = "LAX" });
            AvailableAirfields.Add(new AirfieldDto { Id = Guid.NewGuid(), Name = "San Francisco International", IcaoCode = "KSFO", IataCode = "SFO" });
            AvailableAirfields.Add(new AirfieldDto { Id = Guid.NewGuid(), Name = "John F. Kennedy International", IcaoCode = "KJFK", IataCode = "JFK" });

            // Load existing flight if editing
            if (_flightId.HasValue)
            {
                await LoadFlightAsync(_flightId.Value);
            }
            else
            {
                // Set default values for new flight
                OffBlocks = DateTime.Now.Date.AddHours(9); // 9 AM today
                OnBlocks = DateTime.Now.Date.AddHours(10); // 10 AM today
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading flight edit data: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadFlightAsync(Guid flightId)
    {
        var flight = await _flightService.GetFlightByIdAsync(flightId);
        if (flight == null) return;

        Name = flight.Name;
        FlightNumber = flight.FlightNumber;
        Type = flight.Type;
        OffBlocks = flight.OffBlocks;
        OnBlocks = flight.OnBlocks;
        TotalTime = flight.TotalTime;
        TakeoffsDay = flight.TakeoffsDay;
        TakeoffsNight = flight.TakeoffsNight;
        LandingsDay = flight.LandingsDay;
        LandingsNight = flight.LandingsNight;
        PIC = flight.PIC;
        PICUS = flight.PICUS;
        Copilot = flight.Copilot;
        Dual = flight.Dual;
        Instructor = flight.Instructor;
        Examiner = flight.Examiner;
        Night = flight.Night;
        IFR = flight.IFR;
        InstrumentFlight = flight.IF;
        IFSimulated = flight.IFSimulated;
        CrossCountry = flight.XC;
        Simulator = flight.Simulator;
        MORFiled = flight.MORFiled;
        Notes = flight.Notes;

        // Set selected items
        SelectedAircraft = AvailableAircraft.FirstOrDefault(a => a.Registration == flight.Registration);
        SelectedFrom = AvailableAirfields.FirstOrDefault(af => af.IcaoCode == flight.FromCode);
        SelectedTo = AvailableAirfields.FirstOrDefault(af => af.IcaoCode == flight.ToCode);
        SelectedPIC = AvailablePilots.FirstOrDefault(p => p.Name == flight.PICName);
        SelectedCopilot = AvailablePilots.FirstOrDefault(p => p.Name == flight.CopilotName);
    }

    private void CalculateTotalTime()
    {
        if (OffBlocks.HasValue && OnBlocks.HasValue && OnBlocks.Value > OffBlocks.Value)
        {
            TotalTime = (int)(OnBlocks.Value - OffBlocks.Value).TotalMinutes;
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            IsBusy = true;

            var flightDto = new CreateFlightDto
            {
                Name = Name,
                FlightNumber = FlightNumber,
                Type = Type,
                RegistrationId = SelectedAircraft?.Id,
                FromId = SelectedFrom?.Id,
                ToId = SelectedTo?.Id,
                OffBlocks = OffBlocks,
                OnBlocks = OnBlocks,
                TotalTime = TotalTime,
                TakeoffsDay = TakeoffsDay,
                TakeoffsNight = TakeoffsNight,
                LandingsDay = LandingsDay,
                LandingsNight = LandingsNight,
                PIC = PIC,
                PICUS = PICUS,
                Copilot = Copilot,
                Dual = Dual,
                Instructor = Instructor,
                Examiner = Examiner,
                Night = Night,
                IFR = IFR,
                IF = InstrumentFlight,
                IFSimulated = IFSimulated,
                XC = CrossCountry,
                Simulator = Simulator,
                PICContactId = SelectedPIC?.Id,
                CopilotContactId = SelectedCopilot?.Id,
                Pilot3ContactId = SelectedPilot3?.Id,
                MORFiled = MORFiled,
                Notes = Notes
            };

            if (_flightId.HasValue)
            {
                await _flightService.UpdateFlightAsync(_flightId.Value, new UpdateFlightDto
                {
                    Name = flightDto.Name,
                    FlightNumber = flightDto.FlightNumber,
                    Type = flightDto.Type,
                    RegistrationId = flightDto.RegistrationId,
                    FromId = flightDto.FromId,
                    ToId = flightDto.ToId,
                    OffBlocks = flightDto.OffBlocks,
                    OnBlocks = flightDto.OnBlocks,
                    TotalTime = flightDto.TotalTime,
                    TakeoffsDay = flightDto.TakeoffsDay,
                    TakeoffsNight = flightDto.TakeoffsNight,
                    LandingsDay = flightDto.LandingsDay,
                    LandingsNight = flightDto.LandingsNight,
                    PIC = flightDto.PIC,
                    PICUS = flightDto.PICUS,
                    Copilot = flightDto.Copilot,
                    Dual = flightDto.Dual,
                    Instructor = flightDto.Instructor,
                    Examiner = flightDto.Examiner,
                    Night = flightDto.Night,
                    IFR = flightDto.IFR,
                    IF = flightDto.IF,
                    IFSimulated = flightDto.IFSimulated,
                    XC = flightDto.XC,
                    Simulator = flightDto.Simulator,
                    PICContactId = flightDto.PICContactId,
                    CopilotContactId = flightDto.CopilotContactId,
                    Pilot3ContactId = flightDto.Pilot3ContactId,
                    MORFiled = flightDto.MORFiled,
                    Notes = flightDto.Notes
                });
            }
            else
            {
                await _flightService.CreateFlightAsync(flightDto);
            }

            // Navigate back to flight list
            Cancel();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                $"Error saving flight: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Cancel()
    {
        var mainWindow = System.Windows.Application.Current.MainWindow;
        if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
        {
            mainViewModel.ShowFlightsCommand.Execute(null);
        }
    }
}