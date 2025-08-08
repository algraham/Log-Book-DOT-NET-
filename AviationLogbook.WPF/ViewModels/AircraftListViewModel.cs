using System.Collections.ObjectModel;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class AircraftListViewModel : BaseViewModel
{
    private readonly IAircraftService _aircraftService;
    private ObservableCollection<AirframeDto> _aircraft = new();

    public AircraftListViewModel(IAircraftService aircraftService)
    {
        _aircraftService = aircraftService;
        Title = "Aircraft";
        LoadDataAsync();
    }

    public ObservableCollection<AirframeDto> Aircraft
    {
        get => _aircraft;
        set => SetProperty(ref _aircraft, value);
    }

    private async Task LoadDataAsync()
    {
        IsBusy = true;

        try
        {
            var aircraft = await _aircraftService.GetAllAirframesAsync();
            
            Aircraft.Clear();
            foreach (var airframe in aircraft)
            {
                Aircraft.Add(airframe);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading aircraft: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}