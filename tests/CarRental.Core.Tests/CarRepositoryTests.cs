using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using Xunit;

namespace CarRental.Core.Tests;

public class CarRepositoryTests
{
    private readonly CarRepository _repository = new();

    private static Car CreateCar(string plate)
    {
        return new Car(
            Guid.NewGuid(),
            new LicensePlate(plate),
            "Volkswagen",
            "Golf",
            2022,
            new EconomicCategory(150m, 7, 0.10m),
            new Mileage(25000));
    }

    [Fact]
    public void Add_ValidCar_StoresCar()
    {
        var car = CreateCar("TM25ABC");

        _repository.Add(car);

        Assert.Equal(car, _repository.FindById(car.Id));
    }

    [Fact]
    public void Add_DuplicateNormalizedPlate_Throws()
    {
        _repository.Add(CreateCar("TM25ABC"));

        Assert.Throws<InvalidOperationException>(() =>
            _repository.Add(CreateCar("tm-25-abc")));

        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void FindByPlateNumber_FindsNormalizedPlate()
    {
        var car = CreateCar("TM25ABC");

        _repository.Add(car);

        var result = _repository.FindByPlateNumber(
            new LicensePlate("tm 25 abc"));

        Assert.Equal(car, result);
    }
}
