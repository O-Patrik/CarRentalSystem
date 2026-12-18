using CarRental.Fleet.Models;
using CarRental.Rentals.Models;

namespace CarRental.Rentals.Interfaces;

public interface IRentalVehicleWriter
{
    void Save(Rental rental, Car car);
}
