using CarRental.Reports.Models;

namespace CarRental.Reports.Interfaces;

public interface IReportService
{
    IReadOnlyList<VehicleUsageReport>
        GetVehicleUsage(ReportPeriod period);

    IReadOnlyList<CategoryRevenueReport>
        GetCategoryRevenue(ReportPeriod period);

    IReadOnlyList<RentalStatusReport>
        GetRentalStatusDistribution(ReportPeriod period);

    IReadOnlyList<VehicleRevenueReport>
        GetVehicleRevenue(ReportPeriod period);

    DashboardReport GetDashboard(ReportPeriod period);
}
