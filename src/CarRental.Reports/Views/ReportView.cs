using System.Globalization;
using CarRental.Reports.Models;
using RentalFramework.Core.Abstractions;

namespace CarRental.Reports.Views;

public sealed class ReportView
{
    private readonly IConsoleService _console;

    public ReportView(IConsoleService console)
    {
        _console = console;
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }

    public void ShowPeriod(ReportPeriod period)
    {
        _console.WriteLine(
            $"Period: {period.StartDate:yyyy-MM-dd HH:mm zzz}" +
            $" -> {period.EndDate:yyyy-MM-dd HH:mm zzz}");
    }

    public void RenderDashboard(DashboardReport report)
    {
        _console.WriteLine("\n=== MANAGEMENT DASHBOARD ===");

        ShowPeriod(report.Period);

        _console.WriteLine($"Total vehicles: {report.TotalVehicles}");
        _console.WriteLine($"Available: {report.AvailableVehicles}");
        _console.WriteLine($"Rented: {report.RentedVehicles}");
        _console.WriteLine($"In service: {report.VehiclesInService}");

        _console.WriteLine("\n--- RENTAL STATISTICS ---");

        _console.WriteLine($"Overlapping reservations: {report.TotalRentals}");
        _console.WriteLine($"Payments confirmed: {report.CompletedRentals}");
        _console.WriteLine($"Cancellations: {report.CancelledRentals}");
        _console.WriteLine($"Fleet utilization: {report.AverageUtilizationPercentage:F2}%");

        _console.WriteLine("\n--- FINANCIAL STATISTICS ---");

        _console.WriteLine($"Confirmed revenue: {report.TotalRevenue - report.CancellationRevenue:F2} RON");
        _console.WriteLine($"Cancellation fees due: {report.CancellationRevenue:F2} RON");
        _console.WriteLine($"Extra mileage: {report.ExtraMileageRevenue:F2} RON");
        _console.WriteLine($"Late returns: {report.LateReturnRevenue:F2} RON");
        _console.WriteLine($"Damage charges: {report.DamageCharges:F2} RON");
    }

    public void RenderUsage(
        IReadOnlyList<VehicleUsageReport> reports)
    {
        _console.WriteLine("\n=== VEHICLE UTILIZATION ===");

        if (reports.Count == 0)
        {
            _console.WriteLine("No vehicles found.");
            return;
        }

        foreach (var report in reports)
        {
            _console.WriteLine(
                $"{report.PlateNumber} | " +
                $"{report.Brand} {report.Model} | " +
                $"{report.Category}");

            _console.WriteLine(
                $"Rentals: {report.RentalCount} | " +
                $"Days: {report.RentedDays:F2}/{report.PeriodDays:F2}");

            int filled = Math.Clamp(
                (int)Math.Round(
                    report.UtilizationPercentage / 5m),
                0, 20);

            string bar =
                new string('#', filled) +
                new string('-', 20 - filled);

            _console.WriteLine(
                $"[{bar}] {report.UtilizationPercentage:F2}%");

            _console.WriteLine("");
        }
    }

    public void RenderCategoryRevenue(
        IReadOnlyList<CategoryRevenueReport> reports)
    {
        _console.WriteLine("\n=== REVENUE BY CATEGORY ===");

        if (reports.Count == 0)
            _console.WriteLine("No financial records.");

        foreach (var report in reports)
        {
            _console.WriteLine($"\n{report.Category}");
            _console.WriteLine($"Completed: {report.CompletedRentals}");
            _console.WriteLine($"Cancelled: {report.CancelledRentals}");
            _console.WriteLine($"Base revenue: {report.BaseRevenue:F2} RON");
            _console.WriteLine($"Extra mileage: {report.ExtraMileageRevenue:F2} RON");
            _console.WriteLine($"Late returns: {report.LateReturnRevenue:F2} RON");
            _console.WriteLine($"Damage charges: {report.DamageCharges:F2} RON");
            _console.WriteLine($"Confirmed revenue: {report.TotalRevenue - report.CancellationRevenue:F2} RON");
            _console.WriteLine($"Cancellation fees due: {report.CancellationRevenue:F2} RON");
        }
    }

    public void RenderVehicleRevenue(
        IReadOnlyList<VehicleRevenueReport> reports)
    {
        _console.WriteLine("\n=== REVENUE BY VEHICLE ===");
        _console.WriteLine("Amounts include cancellation fees due.");

        if (reports.Count == 0)
            _console.WriteLine("No financial records.");

        int rank = 1;

        foreach (var report in reports)
        {
            _console.WriteLine(
                $"{rank++}. {report.PlateNumber} | " +
                $"{report.Category} | " +
                $"Completed: {report.CompletedRentals} | " +
                $"{report.TotalRevenue:F2} RON");
        }
    }

    public void RenderStatusDistribution(
        IReadOnlyList<RentalStatusReport> reports)
    {
        _console.WriteLine("\n=== RENTAL STATUS DISTRIBUTION ===");

        int total = reports.Sum(r => r.Count);

        foreach (var report in reports)
        {
            decimal percentage = total == 0
                ? 0m
                : (decimal)report.Count / total * 100m;

            _console.WriteLine(
                $"{report.Status,-15} " +
                $"{report.Count,5} ({percentage:F2}%)");
        }

        _console.WriteLine($"Total: {total}");
    }

    public ReportPeriod? ReadPeriod()
    {
        const string format = "yyyy-MM-dd HH:mm zzz";

        _console.WriteLine(
            "Format: yyyy-MM-dd HH:mm zzz");

        _console.Write("Start date: ");
        string? startText = _console.ReadLine();

        _console.Write("End date (exclusive): ");
        string? endText = _console.ReadLine();

        bool validStart = DateTimeOffset.TryParseExact(
            startText,
            format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var start);

        bool validEnd = DateTimeOffset.TryParseExact(
            endText,
            format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var end);

        if (!validStart || !validEnd || end <= start)
        {
            _console.WriteLine("Invalid reporting period.");
            return null;
        }

        return new ReportPeriod(start, end);
    }
}
