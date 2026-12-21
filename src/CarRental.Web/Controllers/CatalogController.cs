using CarRental.Users.Interfaces;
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
    private readonly IUserPreferencesService _preferences;
    private readonly VehicleImageResolver _images;

    public CatalogController(
        ICarRepository cars,
        VehicleImageResolver images,
        IUserPreferencesService preferences)
    {
        _cars = cars;
        _images = images;
        _preferences = preferences;
    }

    [HttpGet]
    public IActionResult Index(
        string? category,
        string? search)
    {
        var preferences = _preferences.GetCurrent();

        if (!Request.Query.ContainsKey("category") &&
            preferences.DefaultCategory != "All")
        {
            category = preferences.DefaultCategory;
        }

        var filtered = _cars.GetAll()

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

            ;

        var sorted = preferences.DefaultSort switch
        {
            "PriceDesc" => filtered
                .OrderByDescending(car => car.CalculatePrice(1))
                .ThenBy(car => car.Brand),

            "Name" => filtered
                .OrderBy(car => car.Brand)
                .ThenBy(car => car.Model),

            _ => filtered
                .OrderBy(car => car.CalculatePrice(1))
                .ThenBy(car => car.Brand)
        };

        var vehicles = sorted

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

    [HttpGet]
    public IActionResult Details(Guid id)
    {
        if (id == Guid.Empty)
            return NotFound();

        var car = _cars.FindById(id);

        if (car is null ||
            car.Status != CarStatus.Available)
        {
            return NotFound();
        }

        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var today = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow, zone).Date;

        var start = today.AddDays(1).AddHours(10);

        var form = new VehicleDetailsViewModel(
            car.Id,
            car.Brand,
            car.Model,
            car.Year,
            car.Category.Name,
            car.Mileage.Kilometers,
            car.CalculatePrice(1),
            _images.Resolve(car.Brand, car.Model),
            start,
            start.AddDays(3));

        return View(form);
    }
}
