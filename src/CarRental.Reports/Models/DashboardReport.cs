namespace CarRental.Reports.Models;

public sealed record DashboardReport(
    ReportPeriod Period,
    int TotalVehicles,
    int AvailableVehicles,
    int RentedVehicles,
    int VehiclesInService,
    int TotalRentals,
    int CompletedRentals,
    int CancelledRentals,
    decimal TotalRevenue,
    decimal AverageUtilizationPercentage,
    decimal ExtraMileageRevenue,
    decimal LateReturnRevenue,
    decimal DamageCharges,
    decimal CancellationRevenue);
