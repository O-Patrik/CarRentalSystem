using CarRental.Bookings.Services;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using CarRental.TestSupport;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public class CarSearchServiceTests
{
    private static readonly DateTimeOffset Now =
        new(2030, 1, 1, 10, 0, 0, TimeSpan.Zero);

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private readonly CarRepository _repository = new();

    private readonly FakeCurrentUser _session = new();

    private readonly RentalRepository _rentals = new();

    private readonly CategoryCatalog _catalog = new(
        new PricingOptions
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
        });

    private readonly CarSearchService _service;

    public CarSearchServiceTests()
    {
        _session.SignIn(
            Guid.NewGuid(), UserRole.Client);

        _service = new CarSearchService(
            _repository,
            new RentalAvailabilityService(_rentals, new FixedClock()),
            _session,
            _catalog,
            new RentalRulesOptions(),
            new FixedClock(),
            NullLogger<CarSearchService>.Instance);
    }

    private Car AddCar(
        string plate,
        string category = "Economic",
        CarStatus status = CarStatus.Available)
    {
        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate(plate),
            "TestBrand",
            "TestModel",
            2022,
            _catalog.GetByName(category),
            new Mileage(25000),
            status);

        _repository.Add(car);

        return car;
    }

    private static RentalPeriod Period(int days = 7)
    {
        return new RentalPeriod(
            Now.AddDays(1),
            Now.AddDays(1 + days));
    }

    [Fact]
    public void Search_ExcludesUnavailableCars()
    {
        var available = AddCar("TM01ABC");

        AddCar("TM02ABC", "SUV", CarStatus.InService);

        AddCar("TM03ABC", "Premium", CarStatus.Rented);

        var result = Assert.Single(
            _service.Search(Period()));

        Assert.Equal(available.Id, result.Id);
    }

    [Fact]
    public void Search_FiltersByCategory()
    {
        AddCar("TM01ABC");

        var suv = AddCar("TM02ABC", "SUV");

        var result = Assert.Single(
            _service.Search(Period(), "suv"));

        Assert.Equal(suv.Id, result.Id);
    }

    [Fact]
    public void Search_ExcludesOverlappingBooking()
    {
        var car = AddCar("TM01ABC");

        _rentals.Add(new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            car.Id,
            car.PlateNumber.Value,
            car.Category.Name,
            Period(),
            car.Category.DailyRate,
            car.CalculatePrice(Period().Days),
            Now));

        Assert.Empty(_service.Search(Period()));
    }

    [Fact]
    public void Search_CalculatesDiscountedPrice()
    {
        AddCar("TM01ABC");

        var result = Assert.Single(
            _service.Search(Period(7)));

        Assert.Equal(945m, result.TotalPrice);

        Assert.Equal(7, result.RentalDays);
    }

    [Fact]
    public void Search_SortsByTotalPrice()
    {
        AddCar("TM01ABC", "Premium");

        AddCar("TM02ABC", "Economic");

        var results = _service.Search(Period());

        Assert.Equal(
            "Economic", results[0].Category);
    }

    [Fact]
    public void Search_TooManyDays_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.Search(Period(31)));
    }

    [Fact]
    public void Search_PastDate_Throws()
    {
        var period = new RentalPeriod(
            Now.AddDays(-2), Now.AddDays(1));

        Assert.Throws<ArgumentException>(() =>
            _service.Search(period));
    }

    [Fact]
    public void Search_UnauthenticatedUser_Throws()
    {
        _session.SignOut();

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Search(Period()));
    }

    [Fact]
    public void Search_Administrator_Throws()
    {
        _session.SignIn(
            Guid.NewGuid(), UserRole.Administrator);

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Search(Period()));
    }
}

