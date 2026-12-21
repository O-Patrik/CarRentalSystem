namespace CarRental.Web.ViewModels.Fleet;

public sealed record VehicleDetailsViewModel(
    Guid Id,
    string Brand,
    string Model,
    int Year,
    string Category,
    int Kilometers,
    decimal DailyRate,
    string ImageUrl,
    DateTime StartDate,
    DateTime EndDate);
