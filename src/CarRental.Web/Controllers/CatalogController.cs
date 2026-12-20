using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Web.ViewModels.Fleet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[AllowAnonymous]
public sealed class CatalogController : Controller
{
    private readonly ICarRepository _cars;

    public CatalogController(ICarRepository cars)
    {
        _cars = cars;
    }

    [HttpGet]
    public IActionResult Index(
        string? category,
        string? search)
    {
        var vehicles = _cars.GetAll()
            .Where(c => c.Status == CarStatus.Available)
            .Where(c =>
                string.IsNullOrWhiteSpace(category) ||
                c.Category.Name.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase))
            .Where(c =>
                string.IsNullOrWhiteSpace(search) ||
                $"{c.Brand} {c.Model}".Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Category.DailyRate)
            .ThenBy(c => c.Brand)
            .Select(c => new CatalogVehicleViewModel(
                c.Id,
                c.Brand,
                c.Model,
                c.Year,
                c.Category.Name,
                c.Category.DailyRate,
                "/images/vehicles/placeholder.svg"))
            .ToList()
            .AsReadOnly();

        return View(new CatalogViewModel(
            vehicles,
            category,
            search));
    }
}
