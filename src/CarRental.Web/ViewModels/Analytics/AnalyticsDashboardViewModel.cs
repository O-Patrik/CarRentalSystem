using CarRental.Reports.Models;

namespace CarRental.Web.ViewModels.Analytics;

public sealed class AnalyticsDashboardViewModel
{
    public DateTime StartDate { get; init; }

    public DateTime EndDate { get; init; }

    public required DashboardReport Dashboard { get; init; }

    public required IReadOnlyList<VehicleUsageReport>
        VehicleUsage { get; init; }

    public required IReadOnlyList<CategoryRevenueReport>
        CategoryRevenue { get; init; }

    public required IReadOnlyList<RentalStatusReport>
        RentalStatuses { get; init; }

    public required IReadOnlyList<VehicleRevenueReport>
        VehicleRevenue { get; init; }
}
