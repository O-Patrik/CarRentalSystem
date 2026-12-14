using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using RentalFramework.Core.Repositories;

namespace CarRental.Fleet.Repositories;

public sealed class CarRepository : ICarRepository
{
    private readonly IRepository<Car, Guid> _repository =
        new InMemoryRepository<Car, Guid>(car => car.Id);

    public IReadOnlyList<Car> GetAll()
    {
        return _repository.GetAll();
    }

    public Car? FindById(Guid id)
    {
        return _repository.FindById(id);
    }

    public Car? FindByPlateNumber(LicensePlate plateNumber)
    {
        return _repository.GetAll()
            .FirstOrDefault(car =>
                car.PlateNumber == plateNumber);
    }

    public void Add(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        if (FindByPlateNumber(car.PlateNumber) is not null)
        {
            throw new InvalidOperationException(
                "License plate already exists.");
        }

        _repository.Add(car);
    }

    public void Update(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        var existing = FindByPlateNumber(car.PlateNumber);

        if (existing is not null && existing.Id != car.Id)
        {
            throw new InvalidOperationException(
                "License plate already exists.");
        }

        _repository.Update(car);
    }

    public bool Remove(Guid id)
    {
        return _repository.Remove(id);
    }
}
