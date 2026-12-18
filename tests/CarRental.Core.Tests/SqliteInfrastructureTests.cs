using CarRental.Persistence.Sqlite;
using CarRental.Persistence.Sqlite.Transactions;
using CarRental.Shared.Configuration;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class SqliteInfrastructureTests
    : IDisposable
{
    private readonly string _directory =
        Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

    private readonly SqliteConnectionFactory _factory;

    private readonly SqliteDatabaseInitializer _initializer;

    private readonly SqliteTransactionExecutor _executor;

    public SqliteInfrastructureTests()
    {
        _factory = new SqliteConnectionFactory(
            new StorageOptions
            {
                DatabasePath = Path.Combine(
                    _directory,
                    "test.db")
            });

        _initializer = new SqliteDatabaseInitializer(
            _factory,
            NullLogger<SqliteDatabaseInitializer>.Instance);

        _executor = new SqliteTransactionExecutor(
            _factory);
    }

    private long CountCars()
    {
        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            "SELECT COUNT(*) FROM Cars;";

        return Convert.ToInt64(
            command.ExecuteScalar());
    }

    private static void InsertCar(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string plate)
    {
        using var command =
            connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = """
            INSERT INTO Cars
            (
                Id, PlateNumber, Brand, Model,
                Year, Category, Mileage, Status
            )
            VALUES
            (
                $id, $plate, 'BMW', 'M8',
                2025, 'Premium', 10000, 'Available'
            );
            """;

        command.Parameters.AddWithValue(
            "$id", Guid.NewGuid().ToString("D"));

        command.Parameters.AddWithValue(
            "$plate", plate);

        command.ExecuteNonQuery();
    }

    [Fact]
    public void Initialize_CreatesDatabase()
    {
        _initializer.Initialize();

        Assert.True(
            File.Exists(_factory.DatabasePath));
    }

    [Theory]
    [InlineData("Cars")]
    [InlineData("Rentals")]
    public void Initialize_CreatesRequiredTables(
        string table)
    {
        _initializer.Initialize();

        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            SELECT COUNT(*)
            FROM sqlite_master
            WHERE type = 'table'
            AND name = $name;
            """;

        command.Parameters.AddWithValue(
            "$name", table);

        Assert.Equal(
            1L,
            Convert.ToInt64(command.ExecuteScalar()));
    }

    [Fact]
    public void Initialize_Twice_PreservesData()
    {
        _initializer.Initialize();

        _executor.Execute((connection, transaction) =>
        {
            InsertCar(
                connection,
                transaction,
                "TM88BMW");
        });

        _initializer.Initialize();

        Assert.Equal(1L, CountCars());
    }

    [Fact]
    public void Transaction_Success_CommitsChanges()
    {
        _initializer.Initialize();

        _executor.Execute((connection, transaction) =>
        {
            InsertCar(
                connection,
                transaction,
                "TM01ABC");

            InsertCar(
                connection,
                transaction,
                "TM02ABC");
        });

        Assert.Equal(2L, CountCars());
    }

    [Fact]
    public void Transaction_Failure_RollsBackChanges()
    {
        _initializer.Initialize();

        Assert.Throws<InvalidOperationException>(() =>
            _executor.Execute((connection, transaction) =>
            {
                InsertCar(
                    connection,
                    transaction,
                    "TM88BMW");

                throw new InvalidOperationException(
                    "Simulated failure.");
            }));

        Assert.Equal(0L, CountCars());
    }

    [Fact]
    public void DuplicatePlate_RejectsAndRollsBack()
    {
        _initializer.Initialize();

        Assert.Throws<SqliteException>(() =>
            _executor.Execute((connection, transaction) =>
            {
                InsertCar(
                    connection,
                    transaction,
                    "TM88BMW");

                InsertCar(
                    connection,
                    transaction,
                    "tm88bmw");
            }));

        Assert.Equal(0L, CountCars());
    }

    [Fact]
    public void Initialize_SetsSchemaVersion()
    {
        _initializer.Initialize();

        using var connection =
            _factory.OpenConnection();

        using var command =
            connection.CreateCommand();

        command.CommandText =
            "PRAGMA user_version;";

        Assert.Equal(
            1L,
            Convert.ToInt64(command.ExecuteScalar()));
    }

    [Fact]
    public void Initialize_RejectsFutureSchemaVersion()
    {
        _initializer.Initialize();

        using (var connection = _factory.OpenConnection())
        {
            using var command =
                connection.CreateCommand();

            command.CommandText =
                "PRAGMA user_version = 99;";

            command.ExecuteNonQuery();
        }

        Assert.Throws<InvalidOperationException>(
            () => _initializer.Initialize());
    }

    [Fact]
    public void Money_RoundTrip_PreservesPrecision()
    {
        const decimal original = 2600.51m;

        long stored =
            SqliteValueConverter.ToMoney(original);

        Assert.Equal(260051L, stored);

        Assert.Equal(
            original,
            SqliteValueConverter.FromMoney(stored));
    }

    [Fact]
    public void Money_NegativeValue_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => SqliteValueConverter.ToMoney(-1m));
    }

    [Fact]
    public void Money_ExcessivePrecision_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => SqliteValueConverter.ToMoney(1.001m));
    }

    [Fact]
    public void Date_RoundTrip_PreservesOffset()
    {
        var original = new DateTimeOffset(
            2027, 1, 10, 10, 30, 0,
            TimeSpan.FromHours(2));

        var stored =
            SqliteValueConverter.ToDate(original);

        var restored =
            SqliteValueConverter.FromDate(stored);

        Assert.Equal(original, restored);
        Assert.Equal(original.Offset, restored.Offset);
    }

    [Fact]
    public void Guid_RoundTrip_PreservesIdentifier()
    {
        var id = Guid.NewGuid();

        Assert.Equal(
            id,
            SqliteValueConverter.FromId(
                SqliteValueConverter.ToId(id)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Boolean_RoundTrip_PreservesValue(
        bool value)
    {
        Assert.Equal(
            value,
            SqliteValueConverter.FromBoolean(
                SqliteValueConverter.ToBoolean(value)));
    }

    [Fact]
    public void Boolean_InvalidStoredValue_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => SqliteValueConverter.FromBoolean(2));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
}
