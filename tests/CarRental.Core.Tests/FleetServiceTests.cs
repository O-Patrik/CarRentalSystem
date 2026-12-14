using CarRental.Fleet.Models;
using CarRental.Fleet.Repositories;
using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.TestSupport;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public class FleetServiceTests
{
    private readonly CarRepository _repository = new();

    private readonly FakeCurrentUser _currentUser = new();

    private readonly FakeBookingGuard _bookingGuard = new();

    private readonly FleetService _service;

    private sealed class FakeBookingGuard : ICarBookingGuard
    {
        public HashSet<Guid> BookedCars { get; } = new();

        public bool HasActiveOrFutureBookings(Guid carId)
        {
            return BookedCars.Contains(carId);
        }
    }

    public FleetServiceTests()
    {
        var pricing = new PricingOptions
        {
            Economic = new DiscountPricingOptions
            {
                DailyRate = 150m,
                DiscountThreshold = 7,
                Discount = 0.10m
            },

            SUV = new DiscountPricingOptions
            {
                DailyRate = 250m,
                DiscountThreshold = 7,
                Discount = 0.15m
            },

            Premium = new PremiumPricingOptions
            {
                DailyRate = 400m,
                InsurancePerDay = 50m
            }
        };

        _currentUser.SignIn(
            Guid.NewGuid(),
            UserRole.Administrator);

        _service = new FleetService(
            _repository,
            new CategoryCatalog(pricing),
            _currentUser,
            _bookingGuard,
            NullLogger<FleetService>.Instance);
    }

    private CarSummary AddCar(string plate = "TM25ABC")
    {
        return _service.AddCar(
            plate,
            "Volkswagen",
            "Golf",
            2022,
            "Economic",
            25000);
    }

    [Fact]
    public void AddCar_Administrator_CreatesCar()
    {
        var car = AddCar();

        Assert.Equal("TM25ABC", car.PlateNumber);
        Assert.Equal(CarStatus.Available, car.Status);
        Assert.Equal(150m, car.DailyRate);
        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void AddCar_DuplicatePlate_Throws()
    {
        AddCar();

        Assert.Throws<InvalidOperationException>(
            () => AddCar("tm-25-abc"));

        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void AddCar_UnauthenticatedUser_Throws()
    {
        _currentUser.SignOut();

        Assert.Throws<UnauthorizedAccessException>(
            () => AddCar());
    }

    [Fact]
    public void Client_CannotManageFleet()
    {
        var car = AddCar();

        _currentUser.SignIn(
            Guid.NewGuid(),
            UserRole.Client);

        Assert.Throws<UnauthorizedAccessException>(
            () => AddCar("TM26ABC"));

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.GetAll());

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.GetById(car.Id));

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.UpdateCar(
                car.Id, "TM25ABC", "BMW",
                "X5", 2023, "SUV"));

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.DeleteCar(car.Id));

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.EnterService(car.Id));

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.ExitService(car.Id));
    }

    [Fact]
    public void UpdateCar_ValidData_UpdatesCar()
    {
        var car = AddCar();

        _service.UpdateCar(
            car.Id,
            "TM26ABC",
            "BMW",
            "X5",
            2023,
            "SUV");

        var updated = _service.GetById(car.Id);

        Assert.Equal("BMW", updated.Brand);
        Assert.Equal("SUV", updated.Category);
        Assert.Equal("TM26ABC", updated.PlateNumber);
        Assert.Equal(25000, updated.Kilometers);
    }

    [Fact]
    public void UpdateCar_DuplicatePlate_PreservesOriginal()
    {
        var first = AddCar("TM25ABC");
        var second = AddCar("TM26ABC");

        Assert.Throws<InvalidOperationException>(() =>
            _service.UpdateCar(
                second.Id,
                first.PlateNumber,
                "BMW",
                "X5",
                2023,
                "SUV"));

        var original = _service.GetById(second.Id);

        Assert.Equal("TM26ABC", original.PlateNumber);
        Assert.Equal("Volkswagen", original.Brand);
    }

    [Fact]
    public void DeleteCar_WithFutureBookings_Throws()
    {
        var car = AddCar();

        _bookingGuard.BookedCars.Add(car.Id);

        Assert.Throws<InvalidOperationException>(
            () => _service.DeleteCar(car.Id));

        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void DeleteCar_RentedCar_Throws()
    {
        var car = AddCar();

        var entity = _repository.FindById(car.Id)!;

        entity.MarkRented();

        _repository.Update(entity);

        Assert.Throws<InvalidOperationException>(
            () => _service.DeleteCar(car.Id));
    }

    [Fact]
    public void DeleteCar_WithoutBookings_RemovesCar()
    {
        var car = AddCar();

        _service.DeleteCar(car.Id);

        Assert.Empty(_service.GetAll());
    }

    [Fact]
    public void Service_EnterAndExit_UpdatesStatus()
    {
        var car = AddCar();

        _service.EnterService(car.Id);

        Assert.Equal(
            CarStatus.InService,
            _service.GetById(car.Id).Status);

        _service.ExitService(car.Id);

        Assert.Equal(
            CarStatus.Available,
            _service.GetById(car.Id).Status);
    }

    [Fact]
    public void EnterService_WithBookings_Throws()
    {
        var car = AddCar();

        _bookingGuard.BookedCars.Add(car.Id);

        Assert.Throws<InvalidOperationException>(
            () => _service.EnterService(car.Id));

        Assert.Equal(
            CarStatus.Available,
            _service.GetById(car.Id).Status);
    }

    [Fact]
    public void GetById_UnknownCar_Throws()
    {
        Assert.Throws<KeyNotFoundException>(
            () => _service.GetById(Guid.NewGuid()));
    }
}
