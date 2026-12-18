using CarRental.Shared.Enums;

namespace CarRental.Bookings.Models;

public sealed record BookingSummary(
    Guid Id,
    string PlateNumber,
    string Category,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int Days,
    decimal ReservedPrice,
    RentalStatus Status,
    decimal? FinalCost);
