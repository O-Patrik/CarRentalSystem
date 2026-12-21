using Microsoft.Extensions.Logging;

namespace CarRental.Persistence.Sqlite;

public sealed class SqliteDatabaseInitializer
{
    private readonly SqliteConnectionFactory _factory;

    private readonly ILogger<SqliteDatabaseInitializer>
        _logger;

    public SqliteDatabaseInitializer(
        SqliteConnectionFactory factory,
        ILogger<SqliteDatabaseInitializer> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public void Initialize()
    {
        using var connection =
            _factory.OpenConnection();

        using var transaction =
            connection.BeginTransaction();

        using var command =
            connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = "PRAGMA user_version;";

        int version = Convert.ToInt32(
            command.ExecuteScalar());

        if (version > 3)
            throw new InvalidOperationException(
                "Unsupported database schema version.");

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Cars
            (
                Id TEXT NOT NULL PRIMARY KEY,

                PlateNumber TEXT NOT NULL
                    COLLATE NOCASE UNIQUE,

                Brand TEXT NOT NULL,

                Model TEXT NOT NULL,

                Year INTEGER NOT NULL,

                Category TEXT NOT NULL,

                Mileage INTEGER NOT NULL
                    CHECK (Mileage >= 0),

                Status TEXT NOT NULL
                    CHECK (Status IN
                    ('Available', 'Rented', 'InService'))
            );

            CREATE TABLE IF NOT EXISTS Rentals
            (
                Id TEXT NOT NULL PRIMARY KEY,

                ClientId TEXT NOT NULL,

                CarId TEXT NOT NULL,

                PlateNumber TEXT NOT NULL,

                CategoryName TEXT NOT NULL,

                StartDate TEXT NOT NULL,

                EndDate TEXT NOT NULL,

                CreatedAt TEXT NOT NULL,

                DailyRate INTEGER NOT NULL
                    CHECK (DailyRate > 0),

                ReservedPrice INTEGER NOT NULL
                    CHECK (ReservedPrice > 0),

                Status TEXT NOT NULL
                    CHECK (Status IN
                    (
                        'Reserved',
                        'Cancelled',
                        'InProgress',
                        'Returned',
                        'Closed'
                    )),

                FinalCost INTEGER
                    CHECK (FinalCost >= 0),

                CancelledAt TEXT,

                PickedUpAt TEXT,

                PickupMileage INTEGER
                    CHECK (PickupMileage >= 0),

                ReturnedAt TEXT,

                ReturnMileage INTEGER
                    CHECK (ReturnMileage >= 0),

                ClosedAt TEXT,

                HasDamage INTEGER NOT NULL DEFAULT 0
                    CHECK (HasDamage IN (0, 1)),

                ExtraMileageCost INTEGER NOT NULL DEFAULT 0
                    CHECK (ExtraMileageCost >= 0),

                LateReturnCost INTEGER NOT NULL DEFAULT 0
                    CHECK (LateReturnCost >= 0),

                DamageCost INTEGER NOT NULL DEFAULT 0
                    CHECK (DamageCost >= 0),

                CHECK
                (
                    PickupMileage IS NULL OR
                    ReturnMileage IS NULL OR
                    ReturnMileage >= PickupMileage
                ),

                CHECK
                (
                    HasDamage = 1 OR DamageCost = 0
                )
            );

            CREATE INDEX IF NOT EXISTS IX_Rentals_ClientId
                ON Rentals(ClientId);

            CREATE INDEX IF NOT EXISTS IX_Rentals_CarId
                ON Rentals(CarId);

            CREATE INDEX IF NOT EXISTS IX_Rentals_Status
                ON Rentals(Status);

            CREATE INDEX IF NOT EXISTS IX_Rentals_Period
                ON Rentals(StartDate, EndDate);

            CREATE UNIQUE INDEX IF NOT EXISTS
                UX_Rentals_ActiveCar
                ON Rentals(CarId)
                WHERE Status = 'InProgress';

            CREATE TABLE IF NOT EXISTS Users
            (
                Id TEXT NOT NULL PRIMARY KEY,

                Username TEXT NOT NULL
                    COLLATE NOCASE UNIQUE,

                PasswordHash TEXT NOT NULL,

                Role TEXT NOT NULL
                    CHECK (Role IN ('Client', 'Administrator'))
            );

            CREATE TABLE IF NOT EXISTS UserPreferences
            (
                UserId TEXT NOT NULL PRIMARY KEY
                    REFERENCES Users(Id) ON DELETE CASCADE,

                Theme TEXT NOT NULL DEFAULT 'Dark'
                    CHECK (Theme IN ('Dark', 'Light')),

                Animations INTEGER NOT NULL DEFAULT 1
                    CHECK (Animations IN (0, 1)),

                CatalogLayout TEXT NOT NULL DEFAULT 'Grid'
                    CHECK (CatalogLayout IN ('Grid', 'List')),

                DefaultCategory TEXT NOT NULL DEFAULT 'All'
                    CHECK (DefaultCategory IN
                    ('All', 'Economic', 'SUV', 'Premium')),

                DefaultSort TEXT NOT NULL DEFAULT 'PriceAsc'
                    CHECK (DefaultSort IN
                    ('PriceAsc', 'PriceDesc', 'Name'))
            );

            PRAGMA user_version = 3;
            """;

        command.ExecuteNonQuery();

        transaction.Commit();

        _logger.LogInformation(
            "SQLite database initialized at {Path}.",
            _factory.DatabasePath);
    }
}
