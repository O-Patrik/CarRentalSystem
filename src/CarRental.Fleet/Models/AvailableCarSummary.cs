namespace CarRental.Fleet.Models;

public sealed record AvailableCarSummary(
    Guid Id,
    string PlateNumber,
    string Brand,
    string Model,
    int Year,
    string Category,
    decimal DailyRate,
    int RentalDays,
    decimal TotalPrice);
