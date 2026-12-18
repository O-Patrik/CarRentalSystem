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

        services.AddSingleton<BookingSchedule>();

        services.AddSingleton<ICarBookingGuard>(provider =>
            provider.GetRequiredService<BookingSchedule>());

        services.AddSingleton<ICarAvailabilityReader>(provider =>
            provider.GetRequiredService<BookingSchedule>());

        services.AddTransient<IBookingService, BookingService>();

        return services;
    }
}

