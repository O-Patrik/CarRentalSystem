using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Rentals;

public static class RentalsModule
{
    public static IServiceCollection AddRentalsModule(
        this IServiceCollection services)
    {
        services.AddSingleton<JsonRentalRepository>();

        services.AddSingleton<IRentalRepository>(provider =>
        {
            var options =
                provider.GetRequiredService<StorageOptions>();

            return options.Provider.ToUpperInvariant() switch
            {
                "JSON" => provider
                    .GetRequiredService<JsonRentalRepository>(),

                _ => throw new InvalidOperationException(
                    "Unsupported rental storage provider.")
            };
        });

        services.AddTransient<CarRental.Shared.Contracts.IRentalHistoryReader, CarRental.Rentals.Services.RentalHistoryReader>();
        services.AddTransient<CarRental.Rentals.Views.RentalHistoryView>();
        services.AddTransient<CarRental.Rentals.Controllers.RentalHistoryController>();
        services.AddTransient<CarRental.Rentals.Interfaces.IRentalLifecycleService, CarRental.Rentals.Services.RentalLifecycleService>();
        services.AddTransient<CarRental.Rentals.Views.RentalManagementView>();
        services.AddTransient<CarRental.Rentals.Controllers.RentalManagementController>();

        return services;
    }
}
