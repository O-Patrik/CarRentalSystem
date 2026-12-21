using Microsoft.Extensions.DependencyInjection;
using CarRental.Fleet.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests;

public sealed class DatabaseIsolationTests
{
    [Fact]
    public void SeparateFactories_UseIndependentDatabases()
    {
        using var factoryA = new CarRentalWebFactory();
        using var factoryB = new CarRentalWebFactory();

        using var clientA = factoryA.CreateTestClient();
        using var clientB = factoryB.CreateTestClient();

        Assert.NotEqual(
            factoryA.DatabasePath,
            factoryB.DatabasePath);

        Assert.True(File.Exists(factoryA.DatabasePath));
        Assert.True(File.Exists(factoryB.DatabasePath));

        var carId = BookingTestHelper.CreateVehicle(factoryA);

        using var scopeA = factoryA.Services.CreateScope();
        using var scopeB = factoryB.Services.CreateScope();

        var carsA = scopeA.ServiceProvider
            .GetRequiredService<ICarRepository>();

        var carsB = scopeB.ServiceProvider
            .GetRequiredService<ICarRepository>();

        Assert.NotNull(carsA.FindById(carId));
        Assert.Null(carsB.FindById(carId));

        // The same plate is allowed in a separate database.
        BookingTestHelper.CreateVehicle(factoryB);
    }
}
