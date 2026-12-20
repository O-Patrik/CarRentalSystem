using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarRental.Reports.Interfaces;
using CarRental.Web.ViewModels.Analytics;
using CarRental.Reports.Models;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminAnalyticsController : Controller
{
    private readonly IReportService _reports;

    public AdminAnalyticsController(IReportService reports)
    {
        _reports = reports;
    }

    [HttpGet]
    public IActionResult Index(
        DateTime? startDate,
        DateTime? endDate)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var today = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow, zone).Date;

        var firstDay = new DateTime(
            today.Year, today.Month, 1);

        var start = DateTime.SpecifyKind(
            (startDate ?? firstDay.AddMonths(-1)).Date,
            DateTimeKind.Unspecified);

        var end = DateTime.SpecifyKind(
            (endDate ?? firstDay.AddDays(-1)).Date,
            DateTimeKind.Unspecified);

        if (end < start ||
            end == DateTime.MaxValue.Date ||
            (end - start).TotalDays > 365)
            return BadRequest("Invalid reporting period.");

        var endExclusive = end.AddDays(1);

        var period = new ReportPeriod(
            new DateTimeOffset(
                start, zone.GetUtcOffset(start)),
            new DateTimeOffset(
                endExclusive,
                zone.GetUtcOffset(endExclusive)));

        var model = new AnalyticsDashboardViewModel
        {
            StartDate = start,
            EndDate = end,

            Dashboard = _reports.GetDashboard(period),

            VehicleUsage = _reports.GetVehicleUsage(period),

            CategoryRevenue = _reports.GetCategoryRevenue(period),

            RentalStatuses =
                _reports.GetRentalStatusDistribution(period),

            VehicleRevenue = _reports.GetVehicleRevenue(period)
        };

        return View(model);
    }


    [HttpGet]
    public IActionResult Export(
        string report,
        DateTime? startDate,
        DateTime? endDate)
    {
        var result = Index(startDate, endDate);

        if (result is not ViewResult view ||
            view.Model is not AnalyticsDashboardViewModel model)
        {
            return result;
        }

        string[] headers;
        IEnumerable<object?[]> rows;

        switch (report)
        {
            case "category-revenue":

                headers = new[]
                {
                    "Category",
                    "Completed rentals",
                    "Cancelled rentals",
                    "Base revenue (RON)",
                    "Cancellation charges (RON)",
                    "Extra mileage (RON)",
                    "Late returns (RON)",
                    "Damage charges (RON)",
                    "Total including cancellation charges (RON)"
                };

                rows = model.CategoryRevenue.Select(x =>
                    new object?[]
                    {
                        x.Category,
                        x.CompletedRentals,
                        x.CancelledRentals,
                        x.BaseRevenue,
                        x.CancellationRevenue,
                        x.ExtraMileageRevenue,
                        x.LateReturnRevenue,
                        x.DamageCharges,
                        x.TotalRevenue
                    });

                break;

            case "fleet-utilization":

                headers = new[]
                {
                    "Plate number",
                    "Brand",
                    "Model",
                    "Category",
                    "Rental count",
                    "Rented days",
                    "Period days",
                    "Utilization (%)"
                };

                rows = model.VehicleUsage.Select(x =>
                    new object?[]
                    {
                        x.PlateNumber,
                        x.Brand,
                        x.Model,
                        x.Category,
                        x.RentalCount,
                        x.RentedDays,
                        x.PeriodDays,
                        x.UtilizationPercentage
                    });

                break;

            case "vehicle-revenue":

                headers = new[]
                {
                    "Plate number",
                    "Category",
                    "Completed rentals",
                    "Revenue (RON)"
                };

                rows = model.VehicleRevenue.Select(x =>
                    new object?[]
                    {
                        x.PlateNumber,
                        x.Category,
                        x.CompletedRentals,
                        x.TotalRevenue
                    });

                break;

            default:
                return BadRequest("Unknown report type.");
        }

        var bytes = CarRental.Web.Services.Reporting
            .CsvReportWriter.Write(headers, rows);

        var fileName =
            $"{report}_{model.StartDate:yyyy-MM-dd}_{model.EndDate:yyyy-MM-dd}.csv";

        return File(
            bytes,
            "text/csv; charset=utf-8",
            fileName);
    }
}
