using AviationLogbook.Application.Interfaces;

namespace AviationLogbook.WPF.ViewModels;

public class ReportsViewModel : BaseViewModel
{
    private readonly IFlightService _flightService;

    public ReportsViewModel(IFlightService flightService)
    {
        _flightService = flightService;
        Title = "Reports";
    }
}