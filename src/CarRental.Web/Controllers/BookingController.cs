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
}
