using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;

namespace CarRental.Fleet.Models;

public sealed class Car
{
    public Guid Id { get; }

    public LicensePlate PlateNumber { get; private set; }

    public string Brand { get; private set; }

    public string Model { get; private set; }

    public int Year { get; private set; }

    public CarCategory Category { get; private set; }

    public Mileage Mileage { get; private set; }

    public CarStatus Status { get; private set; }

    public Car(
        Guid id,
        LicensePlate plateNumber,
        string brand,
        string model,
        int year,
        CarCategory category,
        Mileage mileage,
        CarStatus status = CarStatus.Available)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid car ID.");

        ValidateDetails(
            plateNumber, brand, model, year, category);

        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid car status.");

        Id = id;
        PlateNumber = plateNumber;
        Brand = brand.Trim();
        Model = model.Trim();
        Year = year;
        Category = category;
        Mileage = mileage;
        Status = status;
    }

    private static void ValidateDetails(
        LicensePlate plateNumber,
        string brand,
        string model,
        int year,
        CarCategory category)
    {
        ArgumentNullException.ThrowIfNull(plateNumber);
        ArgumentNullException.ThrowIfNull(category);

        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand is required.");

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.");

        if (year < 1886 ||
            year > DateTime.UtcNow.Year + 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year));
        }
    }

    public void UpdateDetails(
        LicensePlate plateNumber,
        string brand,
        string model,
        int year,
        CarCategory category)
    {
        if (Status == CarStatus.Rented)
        {
            throw new InvalidOperationException(
                "Cannot edit a rented car.");
        }

        ValidateDetails(
            plateNumber, brand, model, year, category);

        PlateNumber = plateNumber;
        Brand = brand.Trim();
        Model = model.Trim();
        Year = year;
        Category = category;
    }

    public decimal CalculatePrice(int days)
    {
        return Category.CalculatePrice(days);
    }

    public void EnterService()
    {
        if (Status != CarStatus.Available)
        {
            throw new InvalidOperationException(
                "Only available cars can enter service.");
        }

        Status = CarStatus.InService;
    }

    public void ExitService()
    {
        if (Status != CarStatus.InService)
        {
            throw new InvalidOperationException(
                "Car is not in service.");
        }

        Status = CarStatus.Available;
    }

    public void MarkRented()
    {
        if (Status != CarStatus.Available)
        {
            throw new InvalidOperationException(
                "Car is not available.");
        }

        Status = CarStatus.Rented;
    }

    public void CompleteRental(
        Mileage newMileage,
        bool hasDamage)
    {
        if (Status != CarStatus.Rented)
        {
            throw new InvalidOperationException(
                "Car is not rented.");
        }

        if (newMileage.Kilometers < Mileage.Kilometers)
        {
            throw new ArgumentException(
                "Mileage cannot decrease.");
        }

        Mileage = newMileage;

        Status = hasDamage
            ? CarStatus.InService
            : CarStatus.Available;
    }
}
