using CarRental.Bookings.Services;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class BookingServiceTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly CarRepository _cars = new();
    private readonly RentalRepository _rentals = new();
    private readonly TestSession _session = new();
    private readonly TestClock _clock = new();
    private readonly BookingService _service;

    private readonly Guid _carId;

    public BookingServiceTests()
    {
        _session.UserId = Guid.NewGuid();
        _session.Role = UserRole.Client;

        _carId = AddCar("TM88BMW");

        _service = new BookingService(
            _cars,
            new RentalAvailabilityService(_rentals, _clock),
            _rentals,
            _session,
            new RentalRulesOptions(),
            _clock,
            NullLogger<BookingService>.Instance);
    }

    private Guid AddCar(string plate)
    {
        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate(plate),
            "BMW",
            "M8 Competition",
            2024,
            new PremiumCategory(400m, 50m),
            new Mileage(8500));

        _cars.Add(car);

        return car.Id;
    }

    private static RentalPeriod Period(
        int start = 5,
        int duration = 3)
    {
        return new RentalPeriod(
            Now.AddDays(start),
            Now.AddDays(start + duration));
    }

    [Fact]
    public void Reserve_CreatesRental()
    {
        var result = _service.Reserve(
            _carId, Period());

        Assert.Equal(
            RentalStatus.Reserved,
            result.Status);

        Assert.Single(_rentals.GetAll());
    }

    [Fact]
    public void Reserve_UsesPolymorphicPricing()
    {
        var result = _service.Reserve(
            _carId, Period());

        Assert.Equal(1350m, result.ReservedPrice);
    }

    [Fact]
    public void Reserve_DoesNotMarkCarRented()
    {
        _service.Reserve(_carId, Period());

        Assert.Equal(
            CarStatus.Available,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void Reserve_RequiresAuthentication()
    {
        _session.UserId = null;

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.Reserve(
                _carId, Period()));
    }

    [Fact]
    public void Reserve_RejectsAdministrator()
    {
        _session.Role = UserRole.Administrator;

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.Reserve(
                _carId, Period()));
    }

    [Fact]
    public void Reserve_RejectsPastDate()
    {
        Assert.Throws<ArgumentException>(
            () => _service.Reserve(
                _carId, Period(-1, 3)));
    }

    [Fact]
    public void Reserve_RejectsMoreThan30Days()
    {
        Assert.Throws<ArgumentException>(
            () => _service.Reserve(
                _carId, Period(5, 31)));
    }

    [Fact]
    public void Reserve_Accepts30Days()
    {
        var result = _service.Reserve(
            _carId, Period(5, 30));

        Assert.Equal(30, result.Days);
    }

    [Fact]
    public void Reserve_RejectsUnknownVehicle()
    {
        Assert.Throws<KeyNotFoundException>(
            () => _service.Reserve(
                Guid.NewGuid(), Period()));
    }

    [Fact]
    public void Reserve_RejectsVehicleInService()
    {
        var car = _cars.FindById(_carId)!;

        car.EnterService();
        _cars.Update(car);

        Assert.Throws<InvalidOperationException>(
            () => _service.Reserve(
                _carId, Period()));
    }

    [Fact]
    public void Reserve_RejectsRentedVehicle()
    {
        var car = _cars.FindById(_carId)!;

        car.MarkRented();
        _cars.Update(car);

        Assert.Throws<InvalidOperationException>(
            () => _service.Reserve(
                _carId, Period()));
    }

    [Fact]
    public void Reserve_RejectsOverlappingPeriod()
    {
        _service.Reserve(_carId, Period());

        _session.UserId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(
            () => _service.Reserve(
                _carId, Period(6, 3)));
    }

    [Fact]
    public void Reserve_AllowsAdjacentPeriods()
    {
        _service.Reserve(
            _carId, Period(5, 3));

        _service.Reserve(
            _carId, Period(8, 3));

        Assert.Equal(2, _rentals.GetAll().Count);
    }

    [Fact]
    public void Reserve_RejectsThirdActiveRental()
    {
        var secondCar = AddCar("TM89BMW");
        var thirdCar = AddCar("TM90BMW");

        _service.Reserve(_carId, Period());
        _service.Reserve(secondCar, Period());

        Assert.Throws<InvalidOperationException>(
            () => _service.Reserve(
                thirdCar, Period()));
    }

    [Fact]
    public void Cancel_EarlyCancellationIsFree()
    {
        var rental = _service.Reserve(
            _carId, Period());

        var result = _service.Cancel(rental.Id);

        Assert.Equal(0m, result.CancellationFee);

        Assert.Equal(
            RentalStatus.Cancelled,
            _rentals.FindById(rental.Id)!.Status);
    }

    [Fact]
    public void Cancel_Exactly48HoursIsFree()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _clock.Now = rental.StartDate.AddHours(-48);

        var result = _service.Cancel(rental.Id);

        Assert.Equal(0m, result.CancellationFee);
    }

    [Fact]
    public void Cancel_LateCancellationChargesFee()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _clock.Now = rental.StartDate.AddHours(-24);

        var result = _service.Cancel(rental.Id);

        Assert.Equal(400m, result.CancellationFee);
    }

    [Fact]
    public void Cancel_RejectsAnotherClientsRental()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _session.UserId = Guid.NewGuid();

        Assert.Throws<UnauthorizedAccessException>(
            () => _service.Cancel(rental.Id));
    }

    [Fact]
    public void Cancel_ReleasesReservedPeriod()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _service.Cancel(rental.Id);

        var replacement = _service.Reserve(
            _carId, Period());

        Assert.NotEqual(
            rental.Id, replacement.Id);
    }

    [Fact]
    public void Cancel_ReleasesActiveRentalLimit()
    {
        var secondCar = AddCar("TM89BMW");
        var thirdCar = AddCar("TM90BMW");

        var first = _service.Reserve(
            _carId, Period());

        _service.Reserve(secondCar, Period());

        _service.Cancel(first.Id);

        _service.Reserve(thirdCar, Period());

        Assert.Equal(
            2,
            _rentals.GetAll().Count(
                rental => rental.IsActive));
    }

    [Fact]
    public void Cancel_RejectsRepeatedCancellation()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _service.Cancel(rental.Id);

        Assert.Throws<InvalidOperationException>(
            () => _service.Cancel(rental.Id));
    }

    [Fact]
    public void GetMyReservations_ReturnsOnlyOwnReservations()
    {
        var own = _service.Reserve(
            _carId, Period());

        var otherCar = AddCar("TM89BMW");
        var originalClient = _session.UserId;

        _session.UserId = Guid.NewGuid();

        _service.Reserve(otherCar, Period());

        _session.UserId = originalClient;

        var result = Assert.Single(
            _service.GetMyReservations());

        Assert.Equal(own.Id, result.Id);
    }

    [Fact]
    public void GetMyReservations_ExcludesCancelled()
    {
        var rental = _service.Reserve(
            _carId, Period());

        _service.Cancel(rental.Id);

        Assert.Empty(_service.GetMyReservations());
    }

    private sealed class TestSession : ICurrentUser
    {
        public Guid? UserId { get; set; }

        public UserRole? Role { get; set; }

        public bool IsAuthenticated =>
            UserId.HasValue;
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } =
            BookingServiceTests.Now;

        public override DateTimeOffset GetUtcNow()
            => Now;
    }
}

