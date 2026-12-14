using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace CarRental.Fleet.Services;

public sealed class FleetService : IFleetService
{
    private readonly ICarRepository _repository;
    private readonly CategoryCatalog _catalog;
    private readonly ICurrentUser _currentUser;
    private readonly ICarBookingGuard _bookingGuard;
    private readonly ILogger<FleetService> _logger;

    public FleetService(
        ICarRepository repository,
        CategoryCatalog catalog,
        ICurrentUser currentUser,
        ICarBookingGuard bookingGuard,
        ILogger<FleetService> logger)
    {
        _repository = repository;
        _catalog = catalog;
        _currentUser = currentUser;
        _bookingGuard = bookingGuard;
        _logger = logger;
    }

    private void EnsureAdministrator()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.UserId is null ||
            _currentUser.Role != UserRole.Administrator)
        {
            _logger.LogWarning(
                "Unauthorized fleet management attempt.");

            throw new UnauthorizedAccessException(
                "Administrator access required.");
        }
    }

    private Car RequireCar(Guid id)
    {
        return _repository.FindById(id)
            ?? throw new KeyNotFoundException(
                "Car not found.");
    }

    private static CarSummary ToSummary(Car car)
    {
        return new CarSummary(
            car.Id,
            car.PlateNumber.Value,
            car.Brand,
            car.Model,
            car.Year,
            car.Category.Name,
            car.Category.DailyRate,
            car.Mileage.Kilometers,
            car.Status);
    }

    private static Car CopyCar(Car car)
    {
        return new Car(
            car.Id,
            car.PlateNumber,
            car.Brand,
            car.Model,
            car.Year,
            car.Category,
            car.Mileage,
            car.Status);
    }

    public IReadOnlyList<CarSummary> GetAll()
    {
        EnsureAdministrator();

        return _repository.GetAll()
            .OrderBy(car => car.PlateNumber.Value)
            .Select(ToSummary)
            .ToList()
            .AsReadOnly();
    }

    public CarSummary GetById(Guid id)
    {
        EnsureAdministrator();

        return ToSummary(RequireCar(id));
    }

    public CarSummary AddCar(
        string plateNumber,
        string brand,
        string model,
        int year,
        string categoryName,
        int kilometers)
    {
        EnsureAdministrator();

        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate(plateNumber),
            brand,
            model,
            year,
            _catalog.GetByName(categoryName),
            new Mileage(kilometers));

        _repository.Add(car);

        _logger.LogInformation(
            "Administrator {UserId} added car {CarId}.",
            _currentUser.UserId,
            car.Id);

        return ToSummary(car);
    }

    public void UpdateCar(
        Guid id,
        string plateNumber,
        string brand,
        string model,
        int year,
        string categoryName)
    {
        EnsureAdministrator();

        var car = CopyCar(RequireCar(id));

        car.UpdateDetails(
            new LicensePlate(plateNumber),
            brand,
            model,
            year,
            _catalog.GetByName(categoryName));

        _repository.Update(car);

        _logger.LogInformation(
            "Administrator {UserId} updated car {CarId}.",
            _currentUser.UserId,
            id);
    }

    public void DeleteCar(Guid id)
    {
        EnsureAdministrator();

        var car = RequireCar(id);

        if (car.Status == CarStatus.Rented)
        {
            throw new InvalidOperationException(
                "Cannot delete a rented car.");
        }

        if (_bookingGuard.HasActiveOrFutureBookings(id))
        {
            throw new InvalidOperationException(
                "Car has active or future bookings.");
        }

        _repository.Remove(id);

        _logger.LogInformation(
            "Administrator {UserId} deleted car {CarId}.",
            _currentUser.UserId,
            id);
    }

    public void EnterService(Guid id)
    {
        EnsureAdministrator();

        var car = CopyCar(RequireCar(id));

        if (_bookingGuard.HasActiveOrFutureBookings(id))
        {
            throw new InvalidOperationException(
                "Car has active or future bookings.");
        }

        car.EnterService();

        _repository.Update(car);

        _logger.LogInformation(
            "Car {CarId} entered service.",
            id);
    }

    public void ExitService(Guid id)
    {
        EnsureAdministrator();

        var car = CopyCar(RequireCar(id));

        car.ExitService();

        _repository.Update(car);

        _logger.LogInformation(
            "Car {CarId} exited service.",
            id);
    }
}
