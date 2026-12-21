using CarRental.Reports.Interfaces;
using CarRental.Reports.Models;
using CarRental.Rentals.Interfaces;
using CarRental.Shared.Enums;
using CarRental.Web.ViewModels.AdminOverview;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminOverviewController : Controller
{
    private readonly IReportService _reports;
    private readonly IRentalLifecycleService _rentals;
    private readonly TimeProvider _clock;

    public AdminOverviewController(
        IReportService reports,
        IRentalLifecycleService rentals,
        TimeProvider clock)
    {
        _reports = reports;
        _rentals = rentals;
        _clock = clock;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var now = _clock.GetUtcNow();
        var localNow = TimeZoneInfo.ConvertTime(now, zone);

        var monthStart = new DateTime(
            localNow.Year, localNow.Month, 1);

        var start = new DateTimeOffset(
            monthStart, zone.GetUtcOffset(monthStart));

        var period = new ReportPeriod(start, now);

        var dashboard = _reports.GetDashboard(period);
        var rentals = _rentals.GetRentals();

        var model = new AdminOverviewViewModel
        {
            Dashboard = dashboard,

            ActiveReservations = rentals.Count(
                r => r.Status == RentalStatus.Reserved),

            ActiveRentals = rentals.Count(
                r => r.Status == RentalStatus.InProgress),

            PendingPayments = rentals.Count(
                r => r.Status == RentalStatus.Returned),

            UpcomingPickups = rentals
                .Where(r =>
                    r.Status == RentalStatus.Reserved &&
                    r.StartDate < now.AddDays(7))
                .OrderBy(r => r.StartDate)
                .Take(6)
                .ToArray(),

            UpcomingReturns = rentals
                .Where(r =>
                    r.Status == RentalStatus.InProgress &&
                    r.EndDate < now.AddDays(7))
                .OrderBy(r => r.EndDate)
                .Take(6)
                .ToArray(),

            RecentRentals = rentals
                .OrderByDescending(r => r.StartDate)
                .Take(6)
                .ToArray(),

            GeneratedAt = localNow.DateTime
        };

        return View(model);
    }
}
