using CarRental.Bookings.Services;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Wrappers;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalAvailabilityPersistenceTests
    : IDisposable
{
    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            "CarRentalTests",
            Guid.NewGuid().ToString());

    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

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
            new RentalPeriod(
                Now.AddDays(5),
                Now.AddDays(8)),
            400m,
            1350m,
            Now);
    }

    [Fact]
    public void SavedRental_BlocksAvailabilityAfterReload()
    {
        var rental = CreateRental();

        CreateRepository().Add(rental);

        var service = new RentalAvailabilityService(
            CreateRepository(),
            new TestClock());

        Assert.True(
            service.HasOverlap(
                rental.CarId,
                rental.Period));

        Assert.True(
            service.HasActiveOrFutureBookings(
                rental.CarId));
    }

    [Fact]
    public void SavedCancellation_ReleasesAvailabilityAfterReload()
    {
        var repository = CreateRepository();
        var rental = CreateRental();

        repository.Add(rental);

        rental.Cancel(Now.AddDays(1), 48);

        repository.Update(rental);

        var service = new RentalAvailabilityService(
            CreateRepository(),
            new TestClock());

        Assert.False(
            service.HasOverlap(
                rental.CarId,
                rental.Period));

        Assert.False(
            service.HasActiveOrFutureBookings(
                rental.CarId));
    }

    [Fact]
    public void CorruptStorage_DoesNotReportFalseAvailability()
    {
        Directory.CreateDirectory(_directory);

        File.WriteAllText(
            Path.Combine(_directory, "rentals.json"),
            "invalid-json");

        var service = new RentalAvailabilityService(
            CreateRepository(),
            new TestClock());

        var rental = CreateRental();

        Assert.Throws<InvalidOperationException>(
            () => service.HasOverlap(
                rental.CarId,
                rental.Period));

        Assert.Throws<InvalidOperationException>(
            () => service.HasActiveOrFutureBookings(
                rental.CarId));
    }

    private sealed class TestClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
            => Now;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
