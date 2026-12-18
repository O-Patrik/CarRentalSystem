using CarRental.Bookings.Controllers;
using CarRental.Bookings.Views;
using CarRental.Bookings.Interfaces;
using CarRental.Bookings.Services;
using CarRental.Shared.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Bookings;

public static class BookingsModule
{
    public static IServiceCollection AddBookingsModule(
        this IServiceCollection services)
    {
        services.AddSingleton<TimeProvider>(
            TimeProvider.System);

        services.AddSingleton<RentalAvailabilityService>();

        services.AddSingleton<ICarBookingGuard>(provider =>
            provider.GetRequiredService<
                RentalAvailabilityService>());

        services.AddSingleton<ICarAvailabilityReader>(provider =>
            provider.GetRequiredService<
                RentalAvailabilityService>());

        services.AddTransient<
            IBookingService, BookingService>();

        services.AddTransient<BookingView>();
        services.AddTransient<BookingController>();

        return services;
    }
}

