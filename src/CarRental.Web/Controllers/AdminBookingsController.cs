using CarRental.Fleet.Interfaces;
using CarRental.Rentals.Interfaces;
using CarRental.Shared.Enums;
using CarRental.Web.ViewModels.AdminBookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminBookingsController : Controller
{
    private readonly IFleetService _fleet;
    private readonly IRentalLifecycleService _rentals;
    private readonly TimeProvider _clock;

    public AdminBookingsController(
        IFleetService fleet,
        IRentalLifecycleService rentals,
        TimeProvider clock)
    {
        _fleet = fleet;
        _rentals = rentals;
        _clock = clock;
    }

    [HttpGet]
    public IActionResult Index(
        DateTime? week,
        string? search,
        string? category,
        string? status)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var now = _clock.GetUtcNow();
        var today = TimeZoneInfo.ConvertTime(now, zone).Date;

        var selected = (week ?? today).Date;

        if (selected.Year < 2000 || selected.Year > 2100)
            return BadRequest();

        var offset = ((int)selected.DayOfWeek + 6) % 7;
        var weekStart = selected.AddDays(-offset);
        var weekEnd = weekStart.AddDays(7);

        var all = _rentals.GetRentals();

        var vehicles = _fleet.GetAll()
            .Select(c => new BookingCalendarVehicle(
                c.Id,
                $"{c.Brand} {c.Model}",
                c.PlateNumber,
                c.Category))
            .OrderBy(c => c.Name)
            .ToArray();

        var names = vehicles.ToDictionary(
            c => c.Id,
            c => c.Name);

        search = search?.Trim();

        if (!string.IsNullOrWhiteSpace(category) &&
            !new[] { "Economic", "SUV", "Premium" }
                .Contains(category))
            return BadRequest();

        RentalStatus? selectedStatus = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<RentalStatus>(
                    status, out var parsed) ||
                !Enum.IsDefined(parsed) ||
                parsed.ToString() != status)
                return BadRequest();

            selectedStatus = parsed;
        }

        var filtered = all.Where(r =>
        {
            var start = TimeZoneInfo.ConvertTime(
                r.StartDate, zone).DateTime;

            var end = TimeZoneInfo.ConvertTime(
                r.EndDate, zone).DateTime;

            var name = names.GetValueOrDefault(
                r.CarId, r.PlateNumber);

            return start < weekEnd &&
                   end > weekStart &&

                   (string.IsNullOrWhiteSpace(category) ||
                    r.Category == category) &&

                   (!selectedStatus.HasValue ||
                    r.Status == selectedStatus.Value) &&

                   (string.IsNullOrWhiteSpace(search) ||
                    r.PlateNumber.Contains(
                        search, StringComparison.OrdinalIgnoreCase) ||
                    name.Contains(
                        search, StringComparison.OrdinalIgnoreCase));
        })
        .OrderBy(r => r.StartDate)
        .ToArray();

        var filteredVehicles = vehicles.Where(c =>
            (string.IsNullOrWhiteSpace(category) ||
             c.Category == category) &&

            (string.IsNullOrWhiteSpace(search) ||
             c.Name.Contains(
                 search, StringComparison.OrdinalIgnoreCase) ||
             c.PlateNumber.Contains(
                 search, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        return View(new AdminBookingsViewModel
        {
            WeekStart = weekStart,
            Today = today,
            Search = search,
            Category = category,
            Status = status,

            UpcomingBookings = all.Count(r =>
                r.Status == RentalStatus.Reserved &&
                r.StartDate >= now),

            PickupsToday = all.Count(r =>
                r.Status == RentalStatus.Reserved &&
                TimeZoneInfo.ConvertTime(
                    r.StartDate, zone).Date == today),

            ActiveRentals = all.Count(r =>
                r.Status == RentalStatus.InProgress),

            CancelledBookings = filtered.Count(r =>
                r.Status == RentalStatus.Cancelled),

            Vehicles = filteredVehicles,
            Bookings = filtered
        });
    }
}
