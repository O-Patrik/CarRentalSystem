namespace CarRental.Web.ViewModels.Fleet;

public sealed record CatalogViewModel(
    IReadOnlyList<CatalogVehicleViewModel> Vehicles,
    string? Category,
    string? Search);
