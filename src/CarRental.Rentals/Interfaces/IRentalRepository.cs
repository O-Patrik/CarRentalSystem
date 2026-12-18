using CarRental.Rentals.Models;
using RentalFramework.Core.Repositories;

namespace CarRental.Rentals.Interfaces;

public interface IRentalRepository :
    IRepository<Rental, Guid>
{
    IReadOnlyList<Rental> FindByClientId(Guid clientId);

    IReadOnlyList<Rental> FindByCarId(Guid carId);
}
