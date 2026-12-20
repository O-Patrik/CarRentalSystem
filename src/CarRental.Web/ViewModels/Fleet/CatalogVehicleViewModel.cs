namespace CarRental.Web.ViewModels.Fleet;

public sealed record CatalogVehicleViewModel(
    Guid Id,
    string Brand,
    string Model,
    int Year,
    string Category,
    decimal DailyRate,
    string ImageUrl);
