using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Users.Interfaces;
using CarRental.Users.Services;
using CarRental.Fleet;
using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Services;
using CarRental.Bookings.Interfaces;
using CarRental.Bookings.Services;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Services;
using CarRental.Reports.Interfaces;
using CarRental.Reports.Services;
using CarRental.Persistence;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.Wrappers;

namespace CarRental.Web.Infrastructure.DependencyInjection;

public static class WebBusinessExtensions
{
    public static IServiceCollection AddWebBusiness(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var storage = configuration
            .GetRequiredSection("Storage")
            .Get<StorageOptions>()
            ?? throw new InvalidOperationException(
                "Missing storage configuration.");

        var rules = configuration
            .GetRequiredSection("RentalRules")
            .Get<RentalRulesOptions>()
            ?? throw new InvalidOperationException(
                "Missing rental rules.");

        var pricing = configuration
            .GetRequiredSection("Pricing")
            .Get<PricingOptions>()
            ?? throw new InvalidOperationException(
                "Missing pricing configuration.");

        services.AddSingleton(storage);
        services.AddSingleton(rules);
        services.AddSingleton(pricing);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(new CategoryCatalog(pricing));

        services.AddSingleton<IFileStorage, FileWrapper>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        services.AddSqliteProvider();

        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IProfileService, ProfileService>();

        services.AddScoped<RentalAvailabilityService>();

        services.AddScoped<ICarBookingGuard>(provider =>
            provider.GetRequiredService<RentalAvailabilityService>());

        services.AddScoped<ICarAvailabilityReader>(provider =>
            provider.GetRequiredService<RentalAvailabilityService>());

        services.AddScoped<IFleetService, FleetService>();
        services.AddScoped<ICarSearchService, CarSearchService>();

        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IRentalHistoryReader, RentalHistoryReader>();
        services.AddScoped<IRentalLifecycleService, RentalLifecycleService>();

        services.AddSingleton<VehicleUsageCalculator>();
        services.AddSingleton<RevenueReportCalculator>();

        services.AddScoped<FleetUsageReportBuilder>();
        services.AddScoped<IReportService, ReportService>();

        services.AddScoped<
            IUserPreferencesService,
            UserPreferencesService>();

        return services;
    }
}
