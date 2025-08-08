using System.Collections.ObjectModel;
using AviationLogbook.Application.DTOs;
using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class PilotListViewModel : BaseViewModel
{
    private readonly IPilotService _pilotService;
    private ObservableCollection<PilotDto> _pilots = new();

    public PilotListViewModel(IPilotService pilotService)
    {
        _pilotService = pilotService;
        Title = "Pilots";
        LoadDataAsync();
    }

    public ObservableCollection<PilotDto> Pilots
    {
        get => _pilots;
        set => SetProperty(ref _pilots, value);
    }

    private async Task LoadDataAsync()
    {
        IsBusy = true;

        try
        {
            var pilots = await _pilotService.GetAllPilotsAsync();
            
            Pilots.Clear();
            foreach (var pilot in pilots)
            {
                Pilots.Add(pilot);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading pilots: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}