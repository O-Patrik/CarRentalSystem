using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Enums;
using Microsoft.Data.Sqlite;

namespace CarRental.Persistence.Sqlite.Repositories;

public sealed class SqliteRentalRepository : IRentalRepository
{
    private readonly SqliteConnectionFactory _factory;

    private const string Columns = """
        Id, ClientId, CarId, PlateNumber,
        CategoryName, StartDate, EndDate,
        DailyRate, ReservedPrice, CreatedAt,
        Status, FinalCost, CancelledAt,
        PickedUpAt, PickupMileage,
        ReturnedAt, ReturnMileage, ClosedAt,
        HasDamage, ExtraMileageCost,
        LateReturnCost, DamageCost
        """;

    public SqliteRentalRepository(
        SqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public IReadOnlyList<Rental> GetAll()
        => Query("");

    public Rental? FindById(Guid id)
        => Query("WHERE Id = $id", id)
            .SingleOrDefault();

    public IReadOnlyList<Rental> FindByClientId(
        Guid clientId)
        => Query("WHERE ClientId = $id", clientId);

    public IReadOnlyList<Rental> FindByCarId(
        Guid carId)
        => Query("WHERE CarId = $id", carId);

    private IReadOnlyList<Rental> Query(
        string condition,
        Guid? id = null)
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            $"SELECT {Columns} FROM Rentals {condition};";

        if (id.HasValue)
            command.Parameters.AddWithValue(
                "$id",
                SqliteValueConverter.ToId(id.Value));

        using var reader = command.ExecuteReader();

        var rentals = new List<Rental>();

        while (reader.Read())
            rentals.Add(ReadRental(reader));

        return rentals.AsReadOnly();
    }

    public void Add(Rental entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText = $"""
            INSERT INTO Rentals ({Columns})
            VALUES
            (
                $id, $clientId, $carId, $plate,
                $category, $start, $end,
                $dailyRate, $reservedPrice, $created,
                $status, $finalCost, $cancelled,
                $pickedUp, $pickupMileage,
                $returned, $returnMileage, $closed,
                $hasDamage, $extraCost,
                $lateCost, $damageCost
            );
            """;

        BindRental(command, entity);

        ExecuteWrite(command);
    }

    public void Update(Rental entity)
    {
        using var connection =
            _factory.OpenConnection();

        Update(entity, connection, null);
    }

    public void Update(
        Rental entity,
        SqliteConnection connection,
        SqliteTransaction? transaction)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var command =
            connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = """
            UPDATE Rentals SET
                ClientId = $clientId,
                CarId = $carId,
                PlateNumber = $plate,
                CategoryName = $category,
                StartDate = $start,
                EndDate = $end,
                DailyRate = $dailyRate,
                ReservedPrice = $reservedPrice,
                CreatedAt = $created,
                Status = $status,
                FinalCost = $finalCost,
                CancelledAt = $cancelled,
                PickedUpAt = $pickedUp,
                PickupMileage = $pickupMileage,
                ReturnedAt = $returned,
                ReturnMileage = $returnMileage,
                ClosedAt = $closed,
                HasDamage = $hasDamage,
                ExtraMileageCost = $extraCost,
                LateReturnCost = $lateCost,
                DamageCost = $damageCost
            WHERE Id = $id;
            """;

        BindRental(command, entity);

        if (ExecuteWrite(command) == 0)
            throw new KeyNotFoundException(
                "Rental not found.");
    }

    public bool Remove(Guid id)
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Rentals WHERE Id = $id;";

        command.Parameters.AddWithValue(
            "$id",
            SqliteValueConverter.ToId(id));

        return ExecuteWrite(command) > 0;
    }

    private static void BindRental(
        SqliteCommand command,
        Rental rental)
    {
        var record =
            RentalStorageRecord.FromRental(rental);

        void Bind(string name, object? value)
        {
            command.Parameters.AddWithValue(
                name,
                value ?? DBNull.Value);
        }

        Bind("$id",
            SqliteValueConverter.ToId(record.Id));

        Bind("$clientId",
            SqliteValueConverter.ToId(record.ClientId));

        Bind("$carId",
            SqliteValueConverter.ToId(record.CarId));

        Bind("$plate", record.PlateNumber);
        Bind("$category", record.CategoryName);

        Bind("$start",
            SqliteValueConverter.ToDate(record.StartDate));

        Bind("$end",
            SqliteValueConverter.ToDate(record.EndDate));

        Bind("$created",
            SqliteValueConverter.ToDate(record.CreatedAt));

        Bind("$dailyRate",
            SqliteValueConverter.ToMoney(record.DailyRate));

        Bind("$reservedPrice",
            SqliteValueConverter.ToMoney(record.ReservedPrice));

        Bind("$status", record.Status.ToString());

        Bind("$finalCost",
            record.FinalCost.HasValue
                ? SqliteValueConverter.ToMoney(
                    record.FinalCost.Value)
                : null);

        Bind("$cancelled",
            NullableDate(record.CancelledAt));

        Bind("$pickedUp",
            NullableDate(record.PickedUpAt));

        Bind("$pickupMileage", record.PickupMileage);

        Bind("$returned",
            NullableDate(record.ReturnedAt));

        Bind("$returnMileage", record.ReturnMileage);

        Bind("$closed",
            NullableDate(record.ClosedAt));

        Bind("$hasDamage",
            SqliteValueConverter.ToBoolean(
                record.HasDamage));

        Bind("$extraCost",
            SqliteValueConverter.ToMoney(
                record.ExtraMileageCost));

        Bind("$lateCost",
            SqliteValueConverter.ToMoney(
                record.LateReturnCost));

        Bind("$damageCost",
            SqliteValueConverter.ToMoney(
                record.DamageCost));
    }

    private static string? NullableDate(
        DateTimeOffset? value)
    {
        return value.HasValue
            ? SqliteValueConverter.ToDate(value.Value)
            : null;
    }

    private static Rental ReadRental(
        SqliteDataReader reader)
    {
        DateTimeOffset Date(int index)
            => SqliteValueConverter.FromDate(
                reader.GetString(index));

        DateTimeOffset? OptionalDate(int index)
            => reader.IsDBNull(index)
                ? null
                : Date(index);

        int? OptionalInt(int index)
            => reader.IsDBNull(index)
                ? null
                : reader.GetInt32(index);

        decimal Money(int index)
            => SqliteValueConverter.FromMoney(
                reader.GetInt64(index));

        decimal? OptionalMoney(int index)
            => reader.IsDBNull(index)
                ? null
                : Money(index);

        Guid Id(int index)
            => SqliteValueConverter.FromId(
                reader.GetString(index));

        var statusText = reader.GetString(10);

        if (!Enum.TryParse<RentalStatus>(
                statusText, out var status) ||
            !Enum.IsDefined(status) ||
            status.ToString() != statusText)
            throw new InvalidOperationException(
                "Invalid stored rental status.");

        var record = new RentalStorageRecord(
            Id: Id(0),
            ClientId: Id(1),
            CarId: Id(2),
            PlateNumber: reader.GetString(3),
            CategoryName: reader.GetString(4),
            StartDate: Date(5),
            EndDate: Date(6),
            DailyRate: Money(7),
            ReservedPrice: Money(8),
            CreatedAt: Date(9),
            Status: status,
            FinalCost: OptionalMoney(11),
            CancelledAt: OptionalDate(12),
            PickedUpAt: OptionalDate(13),
            PickupMileage: OptionalInt(14),
            ReturnedAt: OptionalDate(15),
            ReturnMileage: OptionalInt(16),
            ClosedAt: OptionalDate(17),
            HasDamage:
                SqliteValueConverter.FromBoolean(
                    reader.GetInt64(18)),
            ExtraMileageCost: Money(19),
            LateReturnCost: Money(20),
            DamageCost: Money(21));

        return record.ToRental();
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
                "Rental data violates a database constraint.",
                exception);
        }
        catch (SqliteException exception)
        {
            throw new IOException(
                "Rental storage operation failed.",
                exception);
        }
    }
}
