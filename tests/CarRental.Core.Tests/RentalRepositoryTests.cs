using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.Wrappers;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        "CarRentalTests",
        Guid.NewGuid().ToString());

    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private Rental CreateRental(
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
                Now.AddDays(5),
                Now.AddDays(8)),
            400m,
            1350m,
            Now);
    }

    private JsonRentalRepository CreateJsonRepository(
        IFileStorage? storage = null)
    {
        return new JsonRentalRepository(
            storage ?? new FileWrapper(),
            new StorageOptions
            {
                JsonDirectory = _directory
            },
            NullLogger<JsonRentalRepository>.Instance);
    }

    [Fact]
    public void Repository_AddAndFindRental()
    {
        var repository = new RentalRepository();
        var rental = CreateRental();

        repository.Add(rental);

        Assert.Equal(
            rental.Id,
            repository.FindById(rental.Id)!.Id);
    }

    [Fact]
    public void Repository_FiltersByClient()
    {
        var repository = new RentalRepository();
        var clientId = Guid.NewGuid();

        repository.Add(CreateRental(clientId));
        repository.Add(CreateRental(clientId));
        repository.Add(CreateRental());

        Assert.Equal(
            2,
            repository.FindByClientId(clientId).Count);
    }

    [Fact]
    public void Repository_FiltersByCar()
    {
        var repository = new RentalRepository();
        var carId = Guid.NewGuid();

        repository.Add(CreateRental(carId: carId));
        repository.Add(CreateRental());

        Assert.Single(
            repository.FindByCarId(carId));
    }

    [Fact]
    public void JsonRepository_MissingFileStartsEmpty()
    {
        var repository = CreateJsonRepository();

        Assert.Empty(repository.GetAll());
        Assert.False(repository.IsReadOnly);
    }

    [Fact]
    public void JsonRepository_PersistsRental()
    {
        var repository = CreateJsonRepository();
        var rental = CreateRental();

        repository.Add(rental);

        var reloaded = CreateJsonRepository();
        var saved = reloaded.FindById(rental.Id);

        Assert.NotNull(saved);
        Assert.Equal(rental.ClientId, saved!.ClientId);
        Assert.Equal(rental.ReservedPrice, saved.ReservedPrice);
        Assert.Equal(rental.Period, saved.Period);
    }

    [Fact]
    public void JsonRepository_PersistsCancellation()
    {
        var repository = CreateJsonRepository();
        var rental = CreateRental();

        repository.Add(rental);

        rental.Cancel(
            rental.Period.StartDate.AddHours(-24),
            48);

        repository.Update(rental);

        var saved = CreateJsonRepository()
            .FindById(rental.Id);

        Assert.NotNull(saved);
        Assert.Equal(RentalStatus.Cancelled, saved!.Status);
        Assert.Equal(400m, saved.FinalCost);
        Assert.Equal(rental.CancelledAt, saved.CancelledAt);
    }

    [Fact]
    public void JsonRepository_DuplicateIdIsRejected()
    {
        var repository = CreateJsonRepository();
        var rental = CreateRental();

        repository.Add(rental);

        Assert.Throws<InvalidOperationException>(
            () => repository.Add(rental));

        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void JsonRepository_ReturnsIndependentCopies()
    {
        var repository = CreateJsonRepository();
        var rental = CreateRental();

        repository.Add(rental);

        var copy = repository.FindById(rental.Id)!;

        copy.Cancel(Now.AddDays(1), 48);

        Assert.Equal(
            RentalStatus.Reserved,
            repository.FindById(rental.Id)!.Status);
    }

    [Fact]
    public void JsonRepository_CorruptFileBlocksAccess()
    {
        Directory.CreateDirectory(_directory);

        var path = Path.Combine(
            _directory, "rentals.json");

        File.WriteAllText(path, "invalid-json");

        var repository = CreateJsonRepository();

        Assert.True(repository.IsReadOnly);

        Assert.Throws<InvalidOperationException>(
            () => repository.GetAll());

        Assert.Throws<InvalidOperationException>(
            () => repository.Add(CreateRental()));

        Assert.Equal(
            "invalid-json",
            File.ReadAllText(path));
    }

    [Fact]
    public void JsonRepository_RemovePersists()
    {
        var repository = CreateJsonRepository();
        var rental = CreateRental();

        repository.Add(rental);

        Assert.True(repository.Remove(rental.Id));

        Assert.Empty(
            CreateJsonRepository().GetAll());
    }

    [Fact]
    public void JsonRepository_FailedWritePreservesState()
    {
        var storage = new FailingStorage();
        var repository = CreateJsonRepository(storage);
        var rental = CreateRental();

        repository.Add(rental);

        storage.FailWrites = true;

        var copy = repository.FindById(rental.Id)!;

        copy.Cancel(Now.AddDays(1), 48);

        Assert.Throws<IOException>(
            () => repository.Update(copy));

        Assert.Equal(
            RentalStatus.Reserved,
            repository.FindById(rental.Id)!.Status);
    }

    private sealed class FailingStorage : IFileStorage
    {
        private string? _content;

        public bool FailWrites { get; set; }

        public bool Exists(string path)
            => _content is not null;

        public string? ReadAllText(string path)
            => _content;

        public void WriteAllText(string path, string content)
        {
            if (FailWrites)
                throw new IOException("Simulated failure.");

            _content = content;
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
