using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using RentalFramework.Core.Repositories;

namespace CarRental.Fleet.Interfaces;

public interface ICarRepository : IRepository<Car, Guid>
{
    Car? FindByPlateNumber(LicensePlate plateNumber);
}
