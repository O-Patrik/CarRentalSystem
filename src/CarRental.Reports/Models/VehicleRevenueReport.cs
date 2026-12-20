namespace CarRental.Reports.Models;

public sealed record VehicleRevenueReport(
    Guid CarId,
    string PlateNumber,
    string Category,
    int CompletedRentals,
    decimal TotalRevenue);
