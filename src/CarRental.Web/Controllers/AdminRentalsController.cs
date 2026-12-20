using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarRental.Shared.Enums;
using CarRental.Rentals.Interfaces;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminRentalsController : Controller
{
    private readonly IRentalLifecycleService _rentals;

    public AdminRentalsController(
        IRentalLifecycleService rentals)
    {
        _rentals = rentals;
    }

    [HttpGet]
    public IActionResult Index(RentalStatus? status)
    {
        if (!ModelState.IsValid ||
            (status.HasValue && !Enum.IsDefined(status.Value)))
            return BadRequest();

        ViewData["SelectedStatus"] = status?.ToString() ?? "";

        return View(_rentals.GetRentals(status));
    }

    [HttpGet]
    public IActionResult Details(Guid id)
    {
        var rental = _rentals.GetRentals()
            .FirstOrDefault(x => x.Id == id);

        if (rental is null)
            return NotFound();

        return View(rental);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PickUp(Guid rentalId, int? mileage)
    {
        if (!ModelState.IsValid ||
            rentalId == Guid.Empty ||
            mileage is null or < 0)
            return BadRequest();

        try
        {
            _rentals.PickUp(rentalId, mileage.Value);

            TempData["Success"] =
                "Vehicle handed over successfully.";
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details),
            new { id = rentalId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(
        Guid rentalId,
        int? mileage,
        bool hasDamage,
        decimal? damageCost)
    {
        if (!ModelState.IsValid ||
            rentalId == Guid.Empty ||
            mileage is null or < 0 ||
            damageCost is null or < 0 ||
            (!hasDamage && damageCost != 0))
            return BadRequest();

        try
        {
            var result = _rentals.Return(
                rentalId,
                mileage.Value,
                hasDamage,
                damageCost.Value);

            TempData["Success"] =
                $"Vehicle returned. Final cost: {result.FinalCost:N2} RON.";
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details),
            new { id = rentalId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Close(
        Guid rentalId,
        decimal? paidAmount)
    {
        if (!ModelState.IsValid ||
            rentalId == Guid.Empty ||
            paidAmount is null or < 0)
            return BadRequest();

        try
        {
            var result = _rentals.Close(
                rentalId, paidAmount.Value);

            TempData["Success"] =
                $"Payment recorded: {result.PaidAmount:N2} RON.";
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details),
            new { id = rentalId });
    }
}
