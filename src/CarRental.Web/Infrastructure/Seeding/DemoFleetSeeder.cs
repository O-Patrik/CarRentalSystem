using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;

namespace CarRental.Web.Infrastructure.Seeding;

public sealed class DemoFleetSeeder
{
    private readonly ICarRepository _cars;
    private readonly CategoryCatalog _categories;
    private readonly ILogger<DemoFleetSeeder> _logger;

    public DemoFleetSeeder(
        ICarRepository cars,
        CategoryCatalog categories,
        ILogger<DemoFleetSeeder> logger)
    {
        _cars = cars;
        _categories = categories;
        _logger = logger;
    }

    private sealed record DemoVehicle(
        string Plate,
        string Brand,
        string Model,
        int Year,
        string Category,
        int Kilometers);

    public void Seed()
    {
        DemoVehicle[] vehicles =
        [
            new("TM11DEM", "Dacia", "Logan", 2024, "Economic", 18000),
            new("TM12DEM", "Volkswagen", "Golf", 2023, "Economic", 32000),
            new("TM13DEM", "Skoda", "Octavia", 2024, "Economic", 21000),
            new("TM14DEM", "Toyota", "Corolla", 2025, "Economic", 9000),

            new("TM21DEM", "Hyundai", "Tucson", 2024, "SUV", 22000),
            new("TM22DEM", "BMW", "X5", 2025, "SUV", 12000),
            new("TM23DEM", "Audi", "Q5", 2024, "SUV", 24000),
            new("TM24DEM", "Volvo", "XC60", 2025, "SUV", 8000),

            new("TM31DEM", "BMW", "M8 Competition", 2024, "Premium", 14000),
            new("TM32DEM", "Audi", "RS6 Avant", 2025, "Premium", 7000),
            new("TM33DEM", "Mercedes-Benz", "S-Class", 2025, "Premium", 6000),
            new("TM34DEM", "Porsche", "Panamera", 2025, "Premium", 5000)
        ];

        int added = 0;
        int skipped = 0;

        foreach (var vehicle in vehicles)
        {
            var plate = new LicensePlate(vehicle.Plate);

            if (_cars.FindByPlateNumber(plate) is not null)
            {
                skipped++;
                continue;
            }

            var category = _categories.GetByName(vehicle.Category);

            var car = new Car(
                Guid.NewGuid(),
                plate,
                vehicle.Brand,
                vehicle.Model,
                vehicle.Year,
                category,
                new Mileage(vehicle.Kilometers));

            _cars.Add(car);
            added++;
        }

        _logger.LogInformation(
            "Demo fleet: {Added} added, {Skipped} skipped.",
            added,
            skipped);
    }
}
