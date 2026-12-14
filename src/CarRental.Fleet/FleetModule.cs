using CarRental.Fleet.Views;
using CarRental.Fleet.Controllers;
using CarRental.Fleet.Services;
using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Repositories;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Fleet;

public static class FleetModule
{
    public static IServiceCollection AddFleetPersistence(
        this IServiceCollection services)
    {
        services.AddSingleton<ICarRepository>(provider =>
        {
            var options = provider
                .GetRequiredService<StorageOptions>();

            return options.Provider.ToUpperInvariant() switch
            {
                "JSON" => provider
                    .GetRequiredService<JsonCarRepository>(),

                _ => throw new InvalidOperationException(
                    $"Unsupported storage provider: {options.Provider}")
            };
        });

        services.AddSingleton<JsonCarRepository>();

        services.AddTransient<IFleetService, FleetService>();

        services.AddTransient<ICarSearchService, CarSearchService>();

        services.AddTransient<FleetView>();
        services.AddTransient<CarSearchView>();

        services.AddTransient<FleetController>();
        services.AddTransient<CarSearchController>();

        return services;
    }
}


