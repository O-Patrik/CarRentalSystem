# Persistence Architecture

The system supports two alternative storage providers.

| Feature | JSON | SQLite |
|---|---|---|
| Persistent storage | Yes | Yes |
| Human-readable files | Yes | No |
| Relational queries | No | Yes |
| Database constraints | No | Yes |
| Multi-entity SQL transactions | No | Yes |

## Logical entity relationships

```mermaid
erDiagram
    USERS ||--o{ RENTALS : client_id
    CARS ||--o{ RENTALS : car_id

    USERS {
        string Id PK
        string Username
        string PasswordHash
        string Role
    }

    CARS {
        string Id PK
        string PlateNumber
        string Brand
        string Model
        int Year
        string Category
        int Mileage
        string Status
    }

    RENTALS {
        string Id PK
        string ClientId
        string CarId
        string PlateNumber
        string CategoryName
        string StartDate
        string EndDate
        int DailyRate
        int ReservedPrice
        string Status
        int FinalCost
        string PickedUpAt
        string ReturnedAt
        string ClosedAt
    }
```

The relationships above are logical domain associations,
not a complete physical database schema.

## SQLite implementation

- Parameterized SQL statements.
- Database schema versioning.
- Integer monetary representation in minor currency units.
- ISO 8601 date representation.
- Unique vehicle registration numbers.
- Transactional vehicle and rental updates.
- Historical rental data retained independently of vehicles.

## Limitations

- JSON and SQLite maintain independent datasets.
- Automatic migration between providers is not implemented.
- JSON does not provide database-level transactions.
- Full multi-process concurrency is not guaranteed.
