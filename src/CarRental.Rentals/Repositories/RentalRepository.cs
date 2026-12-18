using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using RentalFramework.Core.Repositories;

namespace CarRental.Rentals.Repositories;

public sealed class RentalRepository : IRentalRepository
{
    private readonly IRepository<Rental, Guid> _repository =
        new InMemoryRepository<Rental, Guid>(rental => rental.Id);

    public IReadOnlyList<Rental> GetAll()
        => _repository.GetAll();

    public Rental? FindById(Guid id)
        => _repository.FindById(id);

    public void Add(Rental rental)
        => _repository.Add(rental);

    public void Update(Rental rental)
        => _repository.Update(rental);

    public bool Remove(Guid id)
        => _repository.Remove(id);

    public IReadOnlyList<Rental> FindByClientId(Guid clientId)
    {
        return GetAll()
            .Where(rental => rental.ClientId == clientId)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Rental> FindByCarId(Guid carId)
    {
        return GetAll()
            .Where(rental => rental.CarId == carId)
            .ToList()
            .AsReadOnly();
    }
}
