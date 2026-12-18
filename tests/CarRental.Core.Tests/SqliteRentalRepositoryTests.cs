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

public sealed class SqliteRentalRepositoryTests
    : IDisposable
{
    private static readonly DateTimeOffset Start =
        new(2027, 1, 10, 10, 0, 0,
            TimeSpan.FromHours(2));

    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

    private readonly SqliteConnectionFactory _factory;

    private readonly SqliteRentalRepository _repository;

    public SqliteRentalRepositoryTests()
    {
        _factory = new SqliteConnectionFactory(
            new StorageOptions
            {
                DatabasePath = Path.Combine(
                    _directory, "test.db")
            });

        new SqliteDatabaseInitializer(
            _factory,
            NullLogger<SqliteDatabaseInitializer>.Instance)
            .Initialize();

        _repository =
            new SqliteRentalRepository(_factory);
    }

    private static Rental CreateRental(
        Guid? clientId = null,
        Guid? carId = null)
    {
        return new Rental(
            Guid.NewGuid(),
            clientId ?? Guid.NewGuid(),
            carId ?? Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            new RentalPeriod(
                Start,
                Start.AddDays(3)),
            400m,
            1350m,
            Start.AddDays(-5));
    }

    private static void ReturnNormally(
        Rental rental)
    {
        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);
    }

    [Fact]
    public void GetAll_EmptyDatabase()
    {
        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Add_PersistsReservedRental()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(rental.Id, restored.Id);
        Assert.Equal(rental.ClientId, restored.ClientId);
        Assert.Equal(rental.CarId, restored.CarId);
        Assert.Equal(RentalStatus.Reserved, restored.Status);
        Assert.Equal(1350m, restored.ReservedPrice);
        Assert.Null(restored.FinalCost);
    }

    [Fact]
    public void Add_PreservesDateOffset()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(
            Start.Offset,
            restored.Period.StartDate.Offset);

        Assert.Equal(
            Start,
            restored.Period.StartDate);
    }

    [Fact]
    public void Update_PersistsFreeCancellation()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.Cancel(Start.AddDays(-3), 48);

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(
            RentalStatus.Cancelled,
            restored.Status);

        Assert.Equal(0m, restored.FinalCost);
    }

    [Fact]
    public void Update_PersistsCancellationFee()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.Cancel(Start.AddHours(-12), 48);

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(400m, restored.FinalCost);

        Assert.Equal(
            Start.AddHours(-12),
            restored.CancelledAt);
    }

    [Fact]
    public void Update_PersistsPickup()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.PickUp(Start, 10000);

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(
            RentalStatus.InProgress,
            restored.Status);

        Assert.Equal(10000, restored.PickupMileage);
        Assert.Equal(Start, restored.PickedUpAt);
    }

    [Fact]
    public void Update_PersistsReturnedRental()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        ReturnNormally(rental);

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(
            RentalStatus.Returned,
            restored.Status);

        Assert.Equal(10900, restored.ReturnMileage);
        Assert.Equal(1350m, restored.FinalCost);
    }

    [Fact]
    public void Update_PersistsItemizedCosts()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(3).AddHours(1),
            11300,
            true,
            450m,
            300,
            0.50m,
            1.5m);

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(200m, restored.ExtraMileageCost);
        Assert.Equal(600m, restored.LateReturnCost);
        Assert.Equal(450m, restored.DamageCost);
        Assert.Equal(2600m, restored.FinalCost);
        Assert.True(restored.HasDamage);
    }

    [Fact]
    public void Update_PersistsClosedRental()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        ReturnNormally(rental);

        rental.Close(Start.AddDays(3).AddHours(1));

        _repository.Update(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        Assert.Equal(
            RentalStatus.Closed,
            restored.Status);

        Assert.Equal(
            Start.AddDays(3).AddHours(1),
            restored.ClosedAt);

        Assert.Equal(1350m, restored.FinalCost);
    }

    [Fact]
    public void FindByClientId_FiltersCorrectly()
    {
        var clientId = Guid.NewGuid();

        _repository.Add(CreateRental(clientId));
        _repository.Add(CreateRental(clientId));
        _repository.Add(CreateRental());

        Assert.Equal(
            2,
            _repository.FindByClientId(clientId).Count);
    }

    [Fact]
    public void FindByCarId_FiltersCorrectly()
    {
        var carId = Guid.NewGuid();

        _repository.Add(CreateRental(carId: carId));
        _repository.Add(CreateRental(carId: carId));
        _repository.Add(CreateRental());

        Assert.Equal(
            2,
            _repository.FindByCarId(carId).Count);
    }

    [Fact]
    public void FindById_UnknownRental_ReturnsNull()
    {
        Assert.Null(
            _repository.FindById(Guid.NewGuid()));
    }

    [Fact]
    public void Add_DuplicateIdentifier_Throws()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        Assert.Throws<InvalidOperationException>(
            () => _repository.Add(rental));
    }

    [Fact]
    public void Update_UnknownRental_Throws()
    {
        Assert.Throws<KeyNotFoundException>(
            () => _repository.Update(CreateRental()));
    }

    [Fact]
    public void Remove_ExistingRental_ReturnsTrue()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        Assert.True(_repository.Remove(rental.Id));

        Assert.Null(
            _repository.FindById(rental.Id));
    }

    [Fact]
    public void Remove_UnknownRental_ReturnsFalse()
    {
        Assert.False(
            _repository.Remove(Guid.NewGuid()));
    }

    [Fact]
    public void NewRepository_PreservesData()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        var newRepository =
            new SqliteRentalRepository(_factory);

        Assert.NotNull(
            newRepository.FindById(rental.Id));
    }

    [Fact]
    public void RestoredRental_CanContinueLifecycle()
    {
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        _repository.Add(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        restored.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);

        _repository.Update(restored);

        Assert.Equal(
            RentalStatus.Returned,
            _repository.FindById(rental.Id)!.Status);
    }

    [Fact]
    public void Transaction_Commit_PersistsRental()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.PickUp(Start, 10000);

        var executor =
            new SqliteTransactionExecutor(_factory);

        executor.Execute((connection, transaction) =>
        {
            _repository.Update(
                rental, connection, transaction);
        });

        Assert.Equal(
            RentalStatus.InProgress,
            _repository.FindById(rental.Id)!.Status);
    }

    [Fact]
    public void Transaction_Rollback_PreservesRental()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        rental.PickUp(Start, 10000);

        var executor =
            new SqliteTransactionExecutor(_factory);

        Assert.Throws<InvalidOperationException>(() =>
            executor.Execute((connection, transaction) =>
            {
                _repository.Update(
                    rental, connection, transaction);

                throw new InvalidOperationException(
                    "Simulated failure.");
            }));

        Assert.Equal(
            RentalStatus.Reserved,
            _repository.FindById(rental.Id)!.Status);
    }

    [Fact]
    public void SameCar_TwoActiveRentals_Throws()
    {
        var carId = Guid.NewGuid();

        var first = CreateRental(carId: carId);
        var second = CreateRental(carId: carId);

        first.PickUp(Start, 10000);
        second.PickUp(Start, 10000);

        _repository.Add(first);

        Assert.Throws<InvalidOperationException>(
            () => _repository.Add(second));
    }

    [Fact]
    public void ChangesWithoutUpdate_AreNotPersisted()
    {
        var rental = CreateRental();

        _repository.Add(rental);

        var restored =
            _repository.FindById(rental.Id)!;

        restored.PickUp(Start, 10000);

        Assert.Equal(
            RentalStatus.Reserved,
            _repository.FindById(rental.Id)!.Status);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
