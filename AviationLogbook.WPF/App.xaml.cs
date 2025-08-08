using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using AviationLogbook.Application.Interfaces;
using AviationLogbook.Application.Services;
using AviationLogbook.Domain.Interfaces;
using AviationLogbook.Infrastructure.Data;
using AviationLogbook.Infrastructure.Repositories;
using AviationLogbook.WPF.ViewModels;

namespace AviationLogbook.WPF;

public partial class App : System.Windows.Application
{
    private readonly IHost _host;

    public App()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                ConfigureServices(services);
            })
            .Build();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Infrastructure
        services.AddDbContext<LogbookDbContext>(options =>
        {
            options.UseSqlite("Data Source=AviationLogbook.db");
        });
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        
        // Application Services
        services.AddScoped<IFlightService, FlightService>();
        services.AddScoped<IAircraftService, AircraftService>();
        services.AddScoped<IPilotService, PilotService>();
        
        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<FlightListViewModel>();
        services.AddTransient<FlightEditViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<AircraftListViewModel>();
        services.AddTransient<PilotListViewModel>();
        services.AddTransient<ReportsViewModel>();
    }

    public static T GetService<T>() where T : class
    {
        return ((App)Current)._host.Services.GetRequiredService<T>();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();
        
        // Seed the database
        using var scope = _host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LogbookDbContext>();
        await SeedData.SeedAsync(context);
        
        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        using (_host)
        {
            await _host.StopAsync();
        }
        base.OnExit(e);
    }
}