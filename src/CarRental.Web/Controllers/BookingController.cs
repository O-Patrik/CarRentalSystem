using CarRental.Bookings.Interfaces;
using CarRental.Fleet.Interfaces;
using CarRental.Shared.ValueObjects;
using CarRental.Web.ViewModels.Bookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "ClientOnly")]
public sealed class BookingController : Controller
{
    private readonly ICarSearchService _search;

    public BookingController(ICarSearchService search)
    {
        _search = search;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new BookingSearchViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Search(BookingSearchViewModel model)
    {
        model.Vehicles = Array.Empty<
            CarRental.Fleet.Models.AvailableCarSummary>();

        model.HasSearched = false;

        if (!ModelState.IsValid)
            return View("Index", model);

        try
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(
                "Europe/Bucharest");

            var start = DateTime.SpecifyKind(
                model.StartDate, DateTimeKind.Unspecified);

            var end = DateTime.SpecifyKind(
                model.EndDate, DateTimeKind.Unspecified);

            if (zone.IsInvalidTime(start) ||
                zone.IsInvalidTime(end) ||
                zone.IsAmbiguousTime(start) ||
                zone.IsAmbiguousTime(end))
            {
                ModelState.AddModelError("",
                    "Please select an unambiguous rental time.");

                return View("Index", model);
            }

            var period = new RentalPeriod(
                new DateTimeOffset(start, zone.GetUtcOffset(start)),
                new DateTimeOffset(end, zone.GetUtcOffset(end)));

            model.Vehicles = _search.Search(
                period, model.Category);

            model.HasSearched = true;
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return View("Index", model);
    }

    [HttpGet]
    public IActionResult Checkout(
        Guid carId,
        DateTime startDate,
        DateTime endDate,
        [FromServices]
        CarRental.Web.Services.VehicleImageResolver images)
    {
        if (!ModelState.IsValid || carId == Guid.Empty)
            return BadRequest();

        try
        {
            var period = CreateRentalPeriod(startDate, endDate);

            var car = _search.Search(period)
                .FirstOrDefault(vehicle => vehicle.Id == carId);

            if (car is null)
            {
                TempData["Error"] =
                    "This vehicle is no longer available.";

                return RedirectToAction(nameof(Index));
            }

            return View(new CheckoutViewModel(
                car.Id,
                car.Brand,
                car.Model,
                car.Category,
                car.Year,
                startDate,
                endDate,
                car.RentalDays,
                car.TotalPrice,
                images.Resolve(car.Brand, car.Model)));
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;

            return RedirectToAction(nameof(Index));
        }
    }

    private static RentalPeriod CreateRentalPeriod(
        DateTime startDate,
        DateTime endDate)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var start = DateTime.SpecifyKind(
            startDate, DateTimeKind.Unspecified);

        var end = DateTime.SpecifyKind(
            endDate, DateTimeKind.Unspecified);

        if (zone.IsInvalidTime(start) ||
            zone.IsInvalidTime(end) ||
            zone.IsAmbiguousTime(start) ||
            zone.IsAmbiguousTime(end))
        {
            throw new ArgumentException(
                "Please select an unambiguous rental time.");
        }

        return new RentalPeriod(
            new DateTimeOffset(start, zone.GetUtcOffset(start)),
            new DateTimeOffset(end, zone.GetUtcOffset(end)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Confirm(
        Guid carId,
        DateTime startDate,
        DateTime endDate,
        [FromServices] IBookingService bookings)
    {
        if (!ModelState.IsValid || carId == Guid.Empty)
            return BadRequest();

        try
        {
            var period = CreateRentalPeriod(startDate, endDate);

            bookings.Reserve(carId, period);

            TempData["Success"] =
                "Your reservation has been confirmed successfully.";

            return RedirectToAction(nameof(MyReservations));
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public IActionResult MyReservations(
        [FromServices] IBookingService bookings)
    {
        return View(bookings.GetMyReservations());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(
        Guid rentalId,
        [FromServices] IBookingService bookings)
    {
        if (!ModelState.IsValid || rentalId == Guid.Empty)
            return BadRequest();

        try
        {
            var result = bookings.Cancel(rentalId);

            TempData["Success"] =
                result.CancellationFee == 0
                    ? "Reservation cancelled free of charge."
                    : $"Reservation cancelled. Cancellation fee: {result.CancellationFee:N2} RON.";

        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(MyReservations));
    }
}
