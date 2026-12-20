# RentalFramework.Core

RentalFramework.Core is a reusable, domain-independent
library developed as part of CarRentalSystem.

## Components

| Component | Responsibility |
|---|---|
| IRepository | Generic repository abstraction |
| InMemoryRepository | Generic in-memory storage |
| IController | Controller contract |
| IView | Generic view contract |
| ConsoleMenu | Reusable menu engine |
| MenuItem | Menu action definition |
| IConsoleService | Console abstraction |
| IFileStorage | File storage abstraction |
| ConsoleWrapper | Console implementation |
| FileWrapper | File storage implementation |

## Independent demonstration

EquipmentRental.Demo demonstrates framework reuse
outside the automotive domain.

The demonstration supports:

- Equipment inventory.
- Availability filtering.
- Equipment rental.
- Rental price calculation.
- Equipment return.
- MVC organization.
- Generic repository reuse.

## Running the demonstration

    dotnet run --project examples/EquipmentRental.Demo

The demonstration uses in-memory persistence.
Its data is reset when the application restarts.

## Design goals

- Domain independence.
- Genericity.
- Testability.
- Extensibility.
- Separation of concerns.
- Reduced code duplication.
