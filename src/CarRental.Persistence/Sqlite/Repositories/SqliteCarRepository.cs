using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;
using Microsoft.Data.Sqlite;

namespace CarRental.Persistence.Sqlite.Repositories;

public sealed class SqliteCarRepository : ICarRepository
{
    private readonly SqliteConnectionFactory _factory;
    private readonly CategoryCatalog _categories;

    private const string Columns =
        "Id, PlateNumber, Brand, Model, " +
        "Year, Category, Mileage, Status";

    public SqliteCarRepository(
        SqliteConnectionFactory factory,
        CategoryCatalog categories)
    {
        _factory = factory;
        _categories = categories;
    }

    public IReadOnlyList<Car> GetAll()
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            $"SELECT {Columns} FROM Cars " +
            "ORDER BY PlateNumber;";

        using var reader = command.ExecuteReader();

        var cars = new List<Car>();

        while (reader.Read())
            cars.Add(ReadCar(reader));

        return cars.AsReadOnly();
    }

    public Car? FindById(Guid id)
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            $"SELECT {Columns} FROM Cars " +
            "WHERE Id = $id;";

        command.Parameters.AddWithValue(
            "$id",
            SqliteValueConverter.ToId(id));

        using var reader = command.ExecuteReader();

        return reader.Read()
            ? ReadCar(reader)
            : null;
    }

    public Car? FindByPlateNumber(
        LicensePlate plateNumber)
    {
        ArgumentNullException.ThrowIfNull(plateNumber);

        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            $"SELECT {Columns} FROM Cars " +
            "WHERE PlateNumber = $plate;";

        command.Parameters.AddWithValue(
            "$plate",
            plateNumber.Value);

        using var reader = command.ExecuteReader();

        return reader.Read()
            ? ReadCar(reader)
            : null;
    }

    public void Add(Car entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Cars
            (
                Id, PlateNumber, Brand, Model,
                Year, Category, Mileage, Status
            )
            VALUES
            (
                $id, $plate, $brand, $model,
                $year, $category, $mileage, $status
            );
            """;

        BindCar(command, entity);

        ExecuteWrite(command);
    }

    public void Update(Car entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var connection =
            _factory.OpenConnection();

        Update(entity, connection, null);
    }

    public void Update(
        Car entity,
        SqliteConnection connection,
        SqliteTransaction? transaction)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var command =
            connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = """
            UPDATE Cars
            SET
                PlateNumber = $plate,
                Brand = $brand,
                Model = $model,
                Year = $year,
                Category = $category,
                Mileage = $mileage,
                Status = $status
            WHERE Id = $id;
            """;

        BindCar(command, entity);

        if (ExecuteWrite(command) == 0)
            throw new KeyNotFoundException(
                "Vehicle not found.");
    }

    public bool Remove(Guid id)
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Cars WHERE Id = $id;";

        command.Parameters.AddWithValue(
            "$id",
            SqliteValueConverter.ToId(id));

        return ExecuteWrite(command) > 0;
    }

    private Car ReadCar(SqliteDataReader reader)
    {
        var statusText = reader.GetString(7);

        if (!Enum.TryParse<CarStatus>(
                statusText,
                out var status) ||
            !Enum.IsDefined(status) ||
            status.ToString() != statusText)
            throw new InvalidOperationException(
                "Invalid stored vehicle status.");

        return new Car(
            SqliteValueConverter.FromId(
                reader.GetString(0)),

            new LicensePlate(
                reader.GetString(1)),

            reader.GetString(2),

            reader.GetString(3),

            reader.GetInt32(4),

            _categories.GetByName(
                reader.GetString(5)),

            new Mileage(
                reader.GetInt32(6)),

            status);
    }

    private static void BindCar(
        SqliteCommand command,
        Car car)
    {
        command.Parameters.AddWithValue(
            "$id",
            SqliteValueConverter.ToId(car.Id));

        command.Parameters.AddWithValue(
            "$plate",
            car.PlateNumber.Value);

        command.Parameters.AddWithValue(
            "$brand",
            car.Brand);

        command.Parameters.AddWithValue(
            "$model",
            car.Model);

        command.Parameters.AddWithValue(
            "$year",
            car.Year);

        command.Parameters.AddWithValue(
            "$category",
            car.Category.Name);

        command.Parameters.AddWithValue(
            "$mileage",
            car.Mileage.Kilometers);

        command.Parameters.AddWithValue(
            "$status",
            car.Status.ToString());
    }

    private static int ExecuteWrite(
        SqliteCommand command)
    {
        try
        {
            return command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
            when (exception.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "Vehicle data violates a database constraint.",
                exception);
        }
        catch (SqliteException exception)
        {
            throw new IOException(
                "Vehicle storage operation failed.",
                exception);
        }
    }
}
