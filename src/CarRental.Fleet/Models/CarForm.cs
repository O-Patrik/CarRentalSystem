namespace CarRental.Fleet.Models;

public sealed record CarForm(
    string PlateNumber,
    string Brand,
    string Model,
    int Year,
    string Category,
    int? Kilometers);
