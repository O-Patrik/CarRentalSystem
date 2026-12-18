using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Wrappers;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalLifecyclePersistenceTests
    : IDisposable
{
    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

    private static readonly DateTimeOffset Start =
        new(2027, 1, 10, 10, 0, 0, TimeSpan.Zero);

    private JsonRentalRepository CreateRepository()
    {
        return new JsonRentalRepository(
            new FileWrapper(),
            new StorageOptions
            {
                JsonDirectory = _directory
            },
            NullLogger<JsonRentalRepository>.Instance);
    }

    private static Rental CreateRental()
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            new RentalPeriod(Start, Start.AddDays(3)),
            400m,
            1350m,
            Start.AddDays(-5));
    }

    [Fact]
    public void ReservedRental_RemainsCompatible()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        repository.Add(rental);

        var restored =
            CreateRepository().FindById(rental.Id);

        Assert.NotNull(restored);
        Assert.Equal(
            RentalStatus.Reserved,
            restored.Status);

        Assert.Null(restored.PickedUpAt);
    }

    [Fact]
    public void Pickup_PersistsStatusAndMileage()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        repository.Add(rental);

        rental.PickUp(Start, 10000);

        repository.Update(rental);

        var restored =
            CreateRepository().FindById(rental.Id);

        Assert.NotNull(restored);
        Assert.Equal(
            RentalStatus.InProgress,
            restored.Status);

        Assert.Equal(Start, restored.PickedUpAt);
        Assert.Equal(10000, restored.PickupMileage);
    }

    [Fact]
    public void Return_PersistsItemizedCosts()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(4),
            11200,
            true,
            500m,
            300,
            0.50m,
            1.5m);

        repository.Add(rental);

        var restored =
            CreateRepository().FindById(rental.Id);

        Assert.NotNull(restored);
        Assert.Equal(
            RentalStatus.Returned,
            restored.Status);

        Assert.Equal(11200, restored.ReturnMileage);
        Assert.Equal(150m, restored.ExtraMileageCost);
        Assert.Equal(600m, restored.LateReturnCost);
        Assert.Equal(500m, restored.DamageCost);
        Assert.Equal(2600m, restored.FinalCost);
        Assert.True(restored.HasDamage);
    }

    [Fact]
    public void ClosedRental_PersistsPaymentDate()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);

        var paymentDate =
            Start.AddDays(3).AddHours(1);

        rental.Close(paymentDate);

        repository.Add(rental);

        var restored =
            CreateRepository().FindById(rental.Id);

        Assert.NotNull(restored);
        Assert.Equal(
            RentalStatus.Closed,
            restored.Status);

        Assert.Equal(paymentDate, restored.ClosedAt);
        Assert.Equal(1350m, restored.FinalCost);
    }

    [Fact]
    public void ReloadedActiveRental_CanBeReturned()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        repository.Add(rental);

        var reloaded = CreateRepository();
        var restored = reloaded.FindById(rental.Id);

        Assert.NotNull(restored);

        restored.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);

        reloaded.Update(restored);

        Assert.Equal(
            RentalStatus.Returned,
            CreateRepository()
                .FindById(rental.Id)!.Status);
    }

    [Fact]
    public void CancelledRental_RemainsCompatible()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        rental.Cancel(Start.AddHours(-24), 48);

        repository.Add(rental);

        var restored =
            CreateRepository().FindById(rental.Id);

        Assert.NotNull(restored);
        Assert.Equal(
            RentalStatus.Cancelled,
            restored.Status);

        Assert.Equal(400m, restored.FinalCost);
        Assert.Null(restored.PickedUpAt);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
