using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;
using CarRental.Persistence.Sqlite;
using CarRental.Persistence.Sqlite.Repositories;
using CarRental.Persistence.Sqlite.Transactions;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class SqliteCarRepositoryTests
    : IDisposable
{
    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

    private readonly SqliteConnectionFactory _factory;
    private readonly SqliteCarRepository _repository;

    public SqliteCarRepositoryTests()
    {
        _factory = new SqliteConnectionFactory(
            new StorageOptions
            {
                DatabasePath = Path.Combine(
                    _directory,
                    "test.db")
            });

        var initializer =
            new SqliteDatabaseInitializer(
                _factory,
                NullLogger<SqliteDatabaseInitializer>.Instance);

        initializer.Initialize();

        _repository = CreateRepository();
    }

    private SqliteCarRepository CreateRepository()
    {
        return new SqliteCarRepository(
            _factory,
            new CategoryCatalog(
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
                }));
    }

    private static Car CreateCar(
        string plate = "TM88BMW")
    {
        return new Car(
            Guid.NewGuid(),
            new LicensePlate(plate),
            "BMW",
            "M8 Competition",
            2025,
            new PremiumCategory(400m, 50m),
            new Mileage(10000));
    }

    [Fact]
    public void GetAll_EmptyDatabase_ReturnsEmptyList()
    {
        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Add_PersistsVehicle()
    {
        var car = CreateCar();

        _repository.Add(car);

        var restored =
            _repository.FindById(car.Id);

        Assert.NotNull(restored);
        Assert.Equal(car.Id, restored.Id);
        Assert.Equal("BMW", restored.Brand);
        Assert.Equal("M8 Competition", restored.Model);
        Assert.Equal("TM88BMW", restored.PlateNumber.Value);
        Assert.Equal(10000, restored.Mileage.Kilometers);
    }

    [Fact]
    public void Add_PreservesCategoryPolymorphism()
    {
        var car = CreateCar();

        _repository.Add(car);

        var restored =
            _repository.FindById(car.Id)!;

        Assert.IsType<PremiumCategory>(
            restored.Category);

        Assert.Equal(
            1350m,
            restored.CalculatePrice(3));
    }

    [Fact]
    public void Add_DuplicateIdentifier_Throws()
    {
        var car = CreateCar();

        _repository.Add(car);

        Assert.Throws<InvalidOperationException>(
            () => _repository.Add(car));
    }

    [Fact]
    public void Add_DuplicatePlate_Throws()
    {
        _repository.Add(CreateCar());

        Assert.Throws<InvalidOperationException>(
            () => _repository.Add(CreateCar()));
    }

    [Fact]
    public void FindById_UnknownVehicle_ReturnsNull()
    {
        Assert.Null(
            _repository.FindById(Guid.NewGuid()));
    }

    [Fact]
    public void FindByPlateNumber_NormalizesPlate()
    {
        var car = CreateCar();

        _repository.Add(car);

        var restored =
            _repository.FindByPlateNumber(
                new LicensePlate("tm88bmw"));

        Assert.NotNull(restored);
        Assert.Equal(car.Id, restored.Id);
    }

    [Fact]
    public void FindByPlateNumber_UnknownPlate_ReturnsNull()
    {
        Assert.Null(
            _repository.FindByPlateNumber(
                new LicensePlate("TM99XYZ")));
    }

    [Fact]
    public void GetAll_ReturnsAllVehicles()
    {
        _repository.Add(CreateCar("TM01ABC"));
        _repository.Add(CreateCar("TM02ABC"));
        _repository.Add(CreateCar("TM03ABC"));

        Assert.Equal(
            3,
            _repository.GetAll().Count);
    }

    [Fact]
    public void Update_PersistsRentedStatus()
    {
        var car = CreateCar();

        _repository.Add(car);

        car.MarkRented();

        _repository.Update(car);

        Assert.Equal(
            CarStatus.Rented,
            _repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void Update_PersistsReturnMileage()
    {
        var car = CreateCar();

        _repository.Add(car);

        car.MarkRented();

        car.CompleteRental(
            new Mileage(11200),
            false);

        _repository.Update(car);

        var restored =
            _repository.FindById(car.Id)!;

        Assert.Equal(
            11200,
            restored.Mileage.Kilometers);

        Assert.Equal(
            CarStatus.Available,
            restored.Status);
    }

    [Fact]
    public void Update_PersistsDamagedVehicleStatus()
    {
        var car = CreateCar();

        _repository.Add(car);

        car.MarkRented();

        car.CompleteRental(
            new Mileage(11200),
            true);

        _repository.Update(car);

        Assert.Equal(
            CarStatus.InService,
            _repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void Update_UnknownVehicle_Throws()
    {
        Assert.Throws<KeyNotFoundException>(
            () => _repository.Update(CreateCar()));
    }

    [Fact]
    public void Remove_ExistingVehicle_ReturnsTrue()
    {
        var car = CreateCar();

        _repository.Add(car);

        Assert.True(
            _repository.Remove(car.Id));

        Assert.Null(
            _repository.FindById(car.Id));
    }

    [Fact]
    public void Remove_UnknownVehicle_ReturnsFalse()
    {
        Assert.False(
            _repository.Remove(Guid.NewGuid()));
    }

    [Fact]
    public void NewRepository_PreservesStoredData()
    {
        var car = CreateCar();

        _repository.Add(car);

        var newRepository =
            CreateRepository();

        Assert.NotNull(
            newRepository.FindById(car.Id));
    }

    [Fact]
    public void ChangesWithoutUpdate_AreNotPersisted()
    {
        var car = CreateCar();

        _repository.Add(car);

        var loaded =
            _repository.FindById(car.Id)!;

        loaded.MarkRented();

        Assert.Equal(
            CarStatus.Available,
            _repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void Transaction_Commit_PersistsUpdate()
    {
        var car = CreateCar();

        _repository.Add(car);

        car.MarkRented();

        var executor =
            new SqliteTransactionExecutor(_factory);

        executor.Execute((connection, transaction) =>
        {
            _repository.Update(
                car,
                connection,
                transaction);
        });

        Assert.Equal(
            CarStatus.Rented,
            _repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void Transaction_Rollback_PreservesOriginalStatus()
    {
        var car = CreateCar();

        _repository.Add(car);

        car.MarkRented();

        var executor =
            new SqliteTransactionExecutor(_factory);

        Assert.Throws<InvalidOperationException>(() =>
            executor.Execute((connection, transaction) =>
            {
                _repository.Update(
                    car,
                    connection,
                    transaction);

                throw new InvalidOperationException(
                    "Simulated operation failure.");
            }));

        Assert.Equal(
            CarStatus.Available,
            _repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void Add_SqlLikeText_IsStoredAsData()
    {
        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM88BMW"),
            "BMW",
            "M8'; DROP TABLE Cars; --",
            2025,
            new PremiumCategory(400m, 50m),
            new Mileage(10000));

        _repository.Add(car);

        var restored =
            _repository.FindById(car.Id)!;

        Assert.Equal(
            car.Model,
            restored.Model);

        Assert.Single(
            _repository.GetAll());
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
