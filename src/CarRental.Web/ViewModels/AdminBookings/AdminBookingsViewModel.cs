using CarRental.Rentals.Models;

namespace CarRental.Web.ViewModels.AdminBookings;

public sealed record BookingCalendarVehicle(
    Guid Id,
    string Name,
    string PlateNumber,
    string Category);

public sealed class AdminBookingsViewModel
{
    public DateTime WeekStart { get; init; }
    public DateTime Today { get; init; }

    public string? Search { get; init; }
    public string? Category { get; init; }
    public string? Status { get; init; }

    public int UpcomingBookings { get; init; }
    public int PickupsToday { get; init; }
    public int ActiveRentals { get; init; }
    public int CancelledBookings { get; init; }

    public required IReadOnlyList<BookingCalendarVehicle>
        Vehicles { get; init; }

    public required IReadOnlyList<RentalManagementSummary>
        Bookings { get; init; }
}
