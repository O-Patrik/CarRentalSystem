using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;
using CarRental.Rentals.Models;
using CarRental.Persistence.Sqlite;
using CarRental.Persistence.Sqlite.Repositories;
using CarRental.Persistence.Sqlite.Transactions;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class SqliteRentalVehicleWriterTests
    : IDisposable
{
    private static readonly DateTimeOffset Start =
        new(2027, 1, 10, 10, 0, 0, TimeSpan.Zero);

    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

    private readonly SqliteCarRepository _cars;
    private readonly SqliteRentalRepository _rentals;
    private readonly SqliteRentalVehicleWriter _writer;

    private readonly Car _car;
    private readonly Rental _rental;

    public SqliteRentalVehicleWriterTests()
    {
        var factory = new SqliteConnectionFactory(
            new StorageOptions
            {
                DatabasePath = Path.Combine(
                    _directory, "test.db")
            });

        new SqliteDatabaseInitializer(
            factory,
            NullLogger<SqliteDatabaseInitializer>.Instance)
            .Initialize();

        var categories = new CategoryCatalog(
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

        _cars = new SqliteCarRepository(
            factory, categories);

        _rentals = new SqliteRentalRepository(factory);

        _writer = new SqliteRentalVehicleWriter(
            new SqliteTransactionExecutor(factory),
            _rentals,
            _cars);

        _car = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM88BMW"),
            "BMW",
            "M8 Competition",
            2025,
            new PremiumCategory(400m, 50m),
            new Mileage(10000));

        _rental = new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            _car.Id,
            _car.PlateNumber.Value,
            "Premium",
            new RentalPeriod(Start, Start.AddDays(3)),
            400m,
            1350m,
            Start.AddDays(-5));

        _cars.Add(_car);
        _rentals.Add(_rental);
    }

    private void PickUp()
    {
        _rental.PickUp(Start, 10000);
        _car.MarkRented();

        _writer.Save(_rental, _car);
    }

    [Fact]
    public void Pickup_PersistsBothEntities()
    {
        PickUp();

        Assert.Equal(
            RentalStatus.InProgress,
            _rentals.FindById(_rental.Id)!.Status);

        Assert.Equal(
            CarStatus.Rented,
            _cars.FindById(_car.Id)!.Status);
    }

    [Fact]
    public void Return_PersistsBothEntities()
    {
        PickUp();

        _rental.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);

        _car.CompleteRental(
            new Mileage(10900), false);

        _writer.Save(_rental, _car);

        Assert.Equal(
            RentalStatus.Returned,
            _rentals.FindById(_rental.Id)!.Status);

        var restored = _cars.FindById(_car.Id)!;

        Assert.Equal(
            CarStatus.Available,
            restored.Status);

        Assert.Equal(
            10900,
            restored.Mileage.Kilometers);
    }

    [Fact]
    public void DamagedReturn_PersistsServiceStatus()
    {
        PickUp();

        _rental.Return(
            Start.AddDays(3),
            10900,
            true,
            500m,
            300,
            0.50m,
            1.5m);

        _car.CompleteRental(
            new Mileage(10900), true);

        _writer.Save(_rental, _car);

        Assert.Equal(
            CarStatus.InService,
            _cars.FindById(_car.Id)!.Status);

        Assert.Equal(
            1850m,
            _rentals.FindById(_rental.Id)!.FinalCost);
    }

    [Fact]
    public void MissingCar_RollsBackRentalUpdate()
    {
        _cars.Remove(_car.Id);

        _rental.PickUp(Start, 10000);
        _car.MarkRented();

        Assert.Throws<KeyNotFoundException>(
            () => _writer.Save(_rental, _car));

        Assert.Equal(
            RentalStatus.Reserved,
            _rentals.FindById(_rental.Id)!.Status);
    }

    [Fact]
    public void MissingRental_DoesNotUpdateCar()
    {
        _rentals.Remove(_rental.Id);

        _rental.PickUp(Start, 10000);
        _car.MarkRented();

        Assert.Throws<KeyNotFoundException>(
            () => _writer.Save(_rental, _car));

        Assert.Equal(
            CarStatus.Available,
            _cars.FindById(_car.Id)!.Status);
    }

    [Fact]
    public void MismatchedIdentifiers_Throws()
    {
        var otherCar = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM99BMW"),
            "BMW",
            "M5",
            2025,
            new PremiumCategory(400m, 50m),
            new Mileage(10000));

        Assert.Throws<InvalidOperationException>(
            () => _writer.Save(_rental, otherCar));
    }

    [Fact]
    public void FailedReturn_PreservesInProgressRental()
    {
        PickUp();

        _cars.Remove(_car.Id);

        _rental.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);

        _car.CompleteRental(
            new Mileage(10900), false);

        Assert.Throws<KeyNotFoundException>(
            () => _writer.Save(_rental, _car));

        var restored =
            _rentals.FindById(_rental.Id)!;

        Assert.Equal(
            RentalStatus.InProgress,
            restored.Status);

        Assert.Null(restored.FinalCost);
        Assert.Null(restored.ReturnedAt);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
