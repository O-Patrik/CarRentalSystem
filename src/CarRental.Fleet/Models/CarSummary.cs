namespace CarRental.Fleet.Models;

public sealed record CarSummary(
    Guid Id,
    string PlateNumber,
    string Brand,
    string Model,
    int Year,
    string Category,
    decimal DailyRate,
    int Kilometers,
    CarStatus Status);
