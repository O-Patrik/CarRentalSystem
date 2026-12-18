using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Rentals.Services;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalLifecycleServiceTests
{
    private static readonly DateTimeOffset Start =
        new(2027, 1, 10, 10, 0, 0, TimeSpan.Zero);

    private readonly RentalRepository _rentals = new();
    private readonly CarRepository _cars = new();
    private readonly TestSession _session = new();
    private readonly TestClock _clock = new();

    private readonly RentalLifecycleService _service;
    private readonly Guid _carId;
    private readonly Guid _rentalId;

    public RentalLifecycleServiceTests()
    {
        _service = new RentalLifecycleService(
            _rentals,
            _cars,
            _session,
            new RentalRulesOptions(),
            _clock,
            NullLogger<RentalLifecycleService>.Instance);

        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM88BMW"),
            "BMW",
            "M8 Competition",
            2025,
            new PremiumCategory(400m, 50m),
            new Mileage(10000));

        _cars.Add(car);
        _carId = car.Id;

        var rental = new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            car.Id,
            car.PlateNumber.Value,
            car.Category.Name,
            new RentalPeriod(Start, Start.AddDays(3)),
            400m,
            1350m,
            Start.AddDays(-5));

        _rentals.Add(rental);
        _rentalId = rental.Id;
    }

    private void PickUp()
    {
        _clock.Now = Start;
        _service.PickUp(_rentalId, 10000);
    }

    private void PrepareReturn()
    {
        PickUp();
        _clock.Now = Start.AddDays(3);
    }

    [Fact]
    public void Pickup_UpdatesBothEntities()
    {
        PickUp();

        Assert.Equal(
            RentalStatus.InProgress,
            _rentals.FindById(_rentalId)!.Status);

        Assert.Equal(
            CarStatus.Rented,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void Pickup_ClientCannotPerformOperation()
    {
        _session.Role = UserRole.Client;

        Assert.Throws<UnauthorizedAccessException>(
            () => PickUp());
    }

    [Fact]
    public void Pickup_WrongMileage_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.PickUp(_rentalId, 9000));
    }

    [Fact]
    public void Pickup_ServiceVehicle_Throws()
    {
        var car = _cars.FindById(_carId)!;

        car.EnterService();
        _cars.Update(car);

        Assert.Throws<InvalidOperationException>(
            () => PickUp());
    }

    [Fact]
    public void Pickup_WrongDate_DoesNotChangeCar()
    {
        _clock.Now = Start.AddDays(-1);

        Assert.Throws<InvalidOperationException>(() =>
            _service.PickUp(_rentalId, 10000));

        Assert.Equal(
            CarStatus.Available,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void Return_OnTime_UpdatesMileageAndStatus()
    {
        PrepareReturn();

        var result = _service.Return(
            _rentalId, 10900, false, 0m);

        var car = _cars.FindById(_carId)!;

        Assert.Equal(1350m, result.FinalCost);
        Assert.Equal(10900, car.Mileage.Kilometers);
        Assert.Equal(CarStatus.Available, car.Status);

        Assert.Equal(
            RentalStatus.Returned,
            _rentals.FindById(_rentalId)!.Status);
    }

    [Fact]
    public void Return_WithDamage_SendsCarToService()
    {
        PrepareReturn();

        var result = _service.Return(
            _rentalId, 10900, true, 500m);

        Assert.Equal(1850m, result.FinalCost);
        Assert.True(result.HasDamage);

        Assert.Equal(
            CarStatus.InService,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void Return_ExtraMileage_ReturnsBreakdown()
    {
        PrepareReturn();

        var result = _service.Return(
            _rentalId, 11200, false, 0m);

        Assert.Equal(1200, result.TravelledKilometers);
        Assert.Equal(900L, result.IncludedKilometers);
        Assert.Equal(300L, result.ExtraKilometers);
        Assert.Equal(150m, result.ExtraMileageCost);
        Assert.Equal(1500m, result.FinalCost);
    }

    [Fact]
    public void Return_Late_AddsPenalty()
    {
        PrepareReturn();

        _clock.Now = Start.AddDays(3).AddMinutes(1);

        var result = _service.Return(
            _rentalId, 10900, false, 0m);

        Assert.Equal(1, result.LateDays);
        Assert.Equal(600m, result.LateReturnCost);
        Assert.Equal(1950m, result.FinalCost);
    }

    [Fact]
    public void Return_CombinedCosts()
    {
        PrepareReturn();

        _clock.Now = Start.AddDays(4);

        var result = _service.Return(
            _rentalId, 11200, true, 500m);

        Assert.Equal(2600m, result.FinalCost);
    }

    [Fact]
    public void Return_WithoutPickup_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _service.Return(
                _rentalId, 10900, false, 0m));
    }

    [Fact]
    public void Return_ClientCannotPerformOperation()
    {
        PrepareReturn();

        _session.Role = UserRole.Client;

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Return(
                _rentalId, 10900, false, 0m));
    }

    [Fact]
    public void Return_InvalidMileage_PreservesState()
    {
        PrepareReturn();

        Assert.Throws<ArgumentException>(() =>
            _service.Return(
                _rentalId, 9000, false, 0m));

        Assert.Equal(
            RentalStatus.InProgress,
            _rentals.FindById(_rentalId)!.Status);

        Assert.Equal(
            CarStatus.Rented,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void Return_Twice_Throws()
    {
        PrepareReturn();

        _service.Return(
            _rentalId, 10900, false, 0m);

        Assert.Throws<InvalidOperationException>(() =>
            _service.Return(
                _rentalId, 10900, false, 0m));
    }

    [Fact]
    public void Return_UnknownRental_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            _service.Return(
                Guid.NewGuid(), 10900, false, 0m));
    }

    [Fact]
    public void Pickup_AnonymousUser_Throws()
    {
        _session.UserId = null;

        Assert.Throws<UnauthorizedAccessException>(
            () => PickUp());
    }

    private sealed class TestSession : ICurrentUser
    {
        public Guid? UserId { get; set; } =
            Guid.NewGuid();

        public UserRole? Role { get; set; } =
            UserRole.Administrator;

        public bool IsAuthenticated =>
            UserId.HasValue;
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = Start;

        public override DateTimeOffset GetUtcNow()
            => Now;
    }

    private void ReturnNormally()
    {
        PrepareReturn();

        _service.Return(
            _rentalId, 10900, false, 0m);
    }

    [Fact]
    public void Close_ExactPayment_ClosesRental()
    {
        ReturnNormally();

        var result = _service.Close(
            _rentalId, 1350m);

        var rental = _rentals.FindById(_rentalId)!;

        Assert.Equal(
            RentalStatus.Closed,
            rental.Status);

        Assert.Equal(1350m, result.PaidAmount);
        Assert.Equal(_rentalId, result.RentalId);
        Assert.Equal(_clock.Now, result.PaidAt);
        Assert.Equal(_clock.Now, rental.ClosedAt);
    }

    [Fact]
    public void Close_InsufficientPayment_Throws()
    {
        ReturnNormally();

        Assert.Throws<ArgumentException>(() =>
            _service.Close(_rentalId, 1000m));

        Assert.Equal(
            RentalStatus.Returned,
            _rentals.FindById(_rentalId)!.Status);
    }

    [Fact]
    public void Close_ExcessivePayment_Throws()
    {
        ReturnNormally();

        Assert.Throws<ArgumentException>(() =>
            _service.Close(_rentalId, 1500m));
    }

    [Fact]
    public void Close_NegativePayment_Throws()
    {
        ReturnNormally();

        Assert.Throws<ArgumentException>(() =>
            _service.Close(_rentalId, -1m));
    }

    [Fact]
    public void Close_ReservedRental_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _service.Close(_rentalId, 1350m));
    }

    [Fact]
    public void Close_ActiveRental_Throws()
    {
        PickUp();

        Assert.Throws<InvalidOperationException>(() =>
            _service.Close(_rentalId, 1350m));
    }

    [Fact]
    public void Close_CancelledRental_Throws()
    {
        var rental = _rentals.FindById(_rentalId)!;

        rental.Cancel(Start.AddDays(-3), 48);
        _rentals.Update(rental);

        Assert.Throws<InvalidOperationException>(() =>
            _service.Close(_rentalId, 0m));
    }

    [Fact]
    public void Close_Twice_Throws()
    {
        ReturnNormally();

        _service.Close(_rentalId, 1350m);

        Assert.Throws<InvalidOperationException>(() =>
            _service.Close(_rentalId, 1350m));
    }

    [Fact]
    public void Close_ClientCannotConfirmPayment()
    {
        ReturnNormally();

        _session.Role = UserRole.Client;

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Close(_rentalId, 1350m));
    }

    [Fact]
    public void Close_AnonymousUser_Throws()
    {
        ReturnNormally();

        _session.UserId = null;

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Close(_rentalId, 1350m));
    }

    [Fact]
    public void Close_DamagedVehicle_RemainsInService()
    {
        PrepareReturn();

        _service.Return(
            _rentalId, 10900, true, 500m);

        _service.Close(_rentalId, 1850m);

        Assert.Equal(
            CarStatus.InService,
            _cars.FindById(_carId)!.Status);
    }

    [Fact]
    public void GetRentals_AdministratorCanListRentals()
    {
        var result = _service.GetRentals();

        var entry = Assert.Single(result);

        Assert.Equal(_rentalId, entry.Id);
        Assert.Equal("TM88BMW", entry.PlateNumber);
        Assert.Equal(1350m, entry.ReservedPrice);
        Assert.Equal(10000, entry.CurrentVehicleMileage);
    }

    [Fact]
    public void GetRentals_FiltersByStatus()
    {
        Assert.Single(
            _service.GetRentals(RentalStatus.Reserved));

        Assert.Empty(
            _service.GetRentals(RentalStatus.Closed));

        ReturnNormally();

        Assert.Empty(
            _service.GetRentals(RentalStatus.Reserved));

        Assert.Single(
            _service.GetRentals(RentalStatus.Returned));
    }

    [Fact]
    public void GetRentals_ClientCannotAccessAdminList()
    {
        _session.Role = UserRole.Client;

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.GetRentals());
    }

    [Fact]
    public void GetRentals_AnonymousUserCannotAccessList()
    {
        _session.UserId = null;

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.GetRentals());
    }

    [Fact]
    public void GetRentals_ClosedRentalShowsFinalCost()
    {
        ReturnNormally();

        _service.Close(_rentalId, 1350m);

        var entry = Assert.Single(
            _service.GetRentals(RentalStatus.Closed));

        Assert.Equal(1350m, entry.FinalCost);
        Assert.NotNull(entry.ClosedAt);
    }

    [Fact]
    public void GetRentals_DeletedVehicleKeepsHistory()
    {
        ReturnNormally();

        _service.Close(_rentalId, 1350m);

        _cars.Remove(_carId);

        var entry = Assert.Single(
            _service.GetRentals(RentalStatus.Closed));

        Assert.Equal("TM88BMW", entry.PlateNumber);
        Assert.Null(entry.CurrentVehicleMileage);
    }

}
