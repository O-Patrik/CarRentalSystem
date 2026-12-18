using CarRental.Fleet.Models;
using CarRental.Rentals.Models;
using CarRental.Rentals.Interfaces;
using CarRental.Persistence.Sqlite.Repositories;

namespace CarRental.Persistence.Sqlite.Transactions;

public sealed class SqliteRentalVehicleWriter
    : IRentalVehicleWriter
{
    private readonly SqliteTransactionExecutor _executor;
    private readonly SqliteRentalRepository _rentals;
    private readonly SqliteCarRepository _cars;

    public SqliteRentalVehicleWriter(
        SqliteTransactionExecutor executor,
        SqliteRentalRepository rentals,
        SqliteCarRepository cars)
    {
        _executor = executor;
        _rentals = rentals;
        _cars = cars;
    }

    public void Save(Rental rental, Car car)
    {
        ArgumentNullException.ThrowIfNull(rental);
        ArgumentNullException.ThrowIfNull(car);

        if (rental.CarId != car.Id)
            throw new InvalidOperationException(
                "Rental and vehicle identifiers do not match.");

        _executor.Execute((connection, transaction) =>
        {
            _rentals.Update(
                rental,
                connection,
                transaction);

            _cars.Update(
                car,
                connection,
                transaction);
        });
    }
}
