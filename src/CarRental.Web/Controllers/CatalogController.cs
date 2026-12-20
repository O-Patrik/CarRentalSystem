using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Web.Services;
using CarRental.Web.ViewModels.Fleet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[AllowAnonymous]
public sealed class CatalogController : Controller
{
    private readonly ICarRepository _cars;
    private readonly VehicleImageResolver _images;

    public CatalogController(
        ICarRepository cars,
        VehicleImageResolver images)
    {
        _cars = cars;
        _images = images;
    }

    [HttpGet]
    public IActionResult Index(
        string? category,
        string? search)
    {
        var vehicles = _cars.GetAll()

            .Where(car =>
                car.Status == CarStatus.Available)

            .Where(car =>
                string.IsNullOrWhiteSpace(category) ||
                car.Category.Name.Equals(
                    category.Trim(),
                    StringComparison.OrdinalIgnoreCase))

            .Where(car =>
                string.IsNullOrWhiteSpace(search) ||
                $"{car.Brand} {car.Model}".Contains(
                    search.Trim(),
                    StringComparison.OrdinalIgnoreCase))

            .OrderBy(car => car.Category.DailyRate)
            .ThenBy(car => car.Brand)

            .Select(car => new CatalogVehicleViewModel(
                car.Id,
                car.Brand,
                car.Model,
                car.Year,
                car.Category.Name,
                car.CalculatePrice(1),
                _images.Resolve(car.Brand, car.Model)))

            .ToList()
            .AsReadOnly();

        return View(new CatalogViewModel(
            vehicles,
            category,
            search));
    }
}
