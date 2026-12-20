namespace CarRental.Reports.Models;

public sealed record VehicleUsageReport(
    Guid CarId,
    string PlateNumber,
    string Brand,
    string Model,
    string Category,
    int RentalCount,
    decimal RentedDays,
    decimal PeriodDays,
    decimal UtilizationPercentage);
