using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public class CarTests
{
    private static Car CreateCar()
    {
        return new Car(
            Guid.NewGuid(),
            new LicensePlate("TM25ABC"),
            "Volkswagen",
            "Golf",
            2022,
            new EconomicCategory(150m, 7, 0.10m),
            new Mileage(25000));
    }

    [Fact]
    public void Constructor_CreatesAvailableCar()
    {
        var car = CreateCar();

        Assert.Equal(CarStatus.Available, car.Status);
        Assert.Equal("TM25ABC", car.PlateNumber.Value);
        Assert.Equal(945m, car.CalculatePrice(7));
    }

    [Fact]
    public void Constructor_EmptyId_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Car(
                Guid.Empty,
                new LicensePlate("TM25ABC"),
                "Volkswagen",
                "Golf",
                2022,
                new EconomicCategory(150m, 7, 0.10m),
                new Mileage(25000)));
    }

    [Fact]
    public void Service_EnterAndExit_UpdatesStatus()
    {
        var car = CreateCar();

        car.EnterService();

        Assert.Equal(CarStatus.InService, car.Status);

        car.ExitService();

        Assert.Equal(CarStatus.Available, car.Status);
    }

    [Fact]
    public void MarkRented_CarInService_Throws()
    {
        var car = CreateCar();

        car.EnterService();

        Assert.Throws<InvalidOperationException>(
            () => car.MarkRented());
    }

    [Fact]
    public void CompleteRental_WithDamage_EntersService()
    {
        var car = CreateCar();

        car.MarkRented();

        car.CompleteRental(new Mileage(25250), true);

        Assert.Equal(CarStatus.InService, car.Status);
        Assert.Equal(25250, car.Mileage.Kilometers);
    }

    [Fact]
    public void CompleteRental_LowerMileage_Throws()
    {
        var car = CreateCar();

        car.MarkRented();

        Assert.Throws<ArgumentException>(() =>
            car.CompleteRental(new Mileage(24000), false));

        Assert.Equal(CarStatus.Rented, car.Status);
        Assert.Equal(25000, car.Mileage.Kilometers);
    }
}
