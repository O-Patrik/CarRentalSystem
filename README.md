# Car Rental System

A modular console-based car rental management application
developed in C# using .NET 10.

## Project Overview

University project focused on Object-Oriented Programming,
software architecture, design patterns and automated testing.

## Planned Features

- User authentication and registration
- Role-based access control
- Vehicle fleet management
- Vehicle availability search
- Reservations and cancellations
- Vehicle pickup and return
- Rental cost and penalty calculation
- Vehicle maintenance management
- Customer rental history
- Administrative reports
- JSON and SQLite persistence

## Architecture

The application follows a Modular Monolith architecture
with feature-oriented MVC modules.

Architectural principles:

- Object-Oriented Programming
- SOLID principles
- Dependency Injection
- Repository Pattern
- Domain-Driven Design
- Model-View-Controller
- Generic Host
- Structured logging
- Configuration-driven business rules

## Solution Structure

| Project | Responsibility |
| --- | --- |
| CarRental.App | Application entry point and navigation |
| CarRental.Shared | Common contracts and configuration |
| CarRental.Fleet | Vehicle management |
| CarRental.Bookings | Reservations and availability |
| CarRental.Rentals | Rental lifecycle and costs |
| CarRental.Reports | Administrative reports |
| CarRental.Persistence | Persistence infrastructure |
| CarRental.Users | Authentication and user management |
| RentalFramework.Core | Reusable application components |
| CarRental.Core.Tests | Core business tests |
| CarRental.Users.Tests | User management tests |
| RentalFramework.Tests | Framework tests |
| CarRental.TestSupport | Shared test doubles |
| EquipmentRental.Demo | Framework reuse demonstration |

## Team Responsibilities

### Patrik

- Application architecture and infrastructure
- Reusable framework
- Fleet management
- Reservations and cancellation
- Rental lifecycle and pricing
- Maintenance management
- Administrative reports
- Core persistence infrastructure
- Core and framework tests

### Vlad

- User accounts and registration
- Authentication and password security
- User sessions and authorization
- Role-specific dashboards
- User profiles
- Customer rental history presentation
- User persistence
- User management tests

## Business Rules

- Rental duration: between 1 and 30 days.
- Included mileage: 300 km per rental day.
- Additional mileage: 0.50 RON per km.
- Late return penalty: 1.5 times the daily rate
  for each started late day.
- Free cancellation at least 48 hours before pickup.
- Late cancellation fee: one daily rental rate.
- Damaged vehicles are placed into maintenance.

Additional team rules:

- Maximum two active rentals per customer.
- Reservations cannot start in the past.

## Getting Started

Requirements:

- .NET 10 SDK
- Git
- Visual Studio Code or Visual Studio

Build:

    dotnet build

Run:

    dotnet run --project src/CarRental.App

Run automated tests:

    dotnet test

## Development Workflow

Both contributors work on the main branch.

- Pull the latest changes before starting work.
- Implement features in small, logical increments.
- Build and run tests before committing.
- Use descriptive commit messages.
- Push completed and verified changes.

## Current Development Status

Day 1 - Infrastructure initialization.

Implemented:

- Modular solution structure
- Generic repository abstraction
- In-memory repository
- Console and file wrappers
- Shared contracts
- Generic Host
- Dependency Injection
- Logging and configuration
- Reusable console navigation
- Shared test infrastructure

Business features and persistent storage implementations
are under development.

## Academic Context

Object-Oriented Programming university project.

## Day 2 Progress

Implemented user management features:

- Encapsulated User entity
- PBKDF2 password hashing with random salt
- In-memory user repository
- Unique case-insensitive usernames
- User authentication and registration
- Client and Administrator roles
- Session management and logout
- MVC login and registration interfaces
- Initial administrator setup
- Users module dependency injection
- Automated user management tests

To initialize a temporary administrator:

    dotnet run --project src/CarRental.App -- --setup-admin

User accounts are currently stored in memory.
JSON persistence and role-specific dashboards are planned
for the next user management development stage.

## Development Progress - Stage 3

**Date: December 14, 2026**

Stages 2 and 3 were completed on the same calendar day.
Stage numbers represent development milestones rather
than separate calendar days.

### Patrik - Fleet Management

- Abstract vehicle categories and polymorphic pricing.
- Economic, SUV and Premium pricing strategies.
- Configuration-based tariffs using appsettings.json.
- Immutable LicensePlate, Mileage and RentalPeriod value objects.
- Encapsulated Car entity and vehicle state transitions.
- Generic repository reuse and fleet CRUD operations.
- Administrator authorization at service level.
- JSON persistence with safe writes and corruption protection.
- Interval-based availability and booking overlap detection.
- LINQ filtering, sorting and price calculation.
- MVC controllers, views and console navigation.
- Integration with the existing authentication system.
- Automated business, persistence and MVC tests.

### Current Limitations

- User accounts are currently stored in memory.
- Booking schedules are not yet persistent.
- Complete rental lifecycle and SQLite support are planned
  for subsequent development stages.

### Next Stage - Vlad

- JSON persistence for user accounts.
- Role-specific dashboards.
- User profile management.
- Session management improvements.
- Integration of existing fleet and search controllers.
- Additional automated tests.

## Development Progress - Stage 4
**Date: 2026-12-17**
### Vlad - Account Persistence, Session and Profile
- JSON user repository with wrapper-based safe writes.
- Persistent client and administrator accounts and password hashes.
- Missing/corrupt file handling and write protection.
- Own profile access and password change with current-password validation.
- Logout after password change; administrator and client dashboards.
- Integration with existing fleet management and vehicle search.
- Automated tests for persistence, profile and access control.
### Remaining Work
- Booking persistence and cancellation: stage 5.
- Rental history: stage 6.
- SQLite user persistence: stage 8.
- Local JSON data and credentials are not committed.

## Stage 5 - Reservation Management

**Implemented by Oltean Patrik**

### Features

- Vehicle reservation for authenticated clients.
- Reservation periods between 1 and 30 days.
- Category-based pricing and discounts.
- Prevention of overlapping reservations.
- Maximum of two active rentals per client.
- Prevention of reservations starting in the past.
- Reservation cancellation with configurable fees.
- Persistent rental storage using JSON.
- Client reservation management through MVC.
- Fleet protection against conflicting operations.

### Business Rules

| Rule | Implementation |
|---|---|
| Rental duration | 1-30 days |
| Active rental limit | 2 per client |
| Free cancellation | At least 48 hours before pickup |
| Late cancellation | One category daily rate |
| Overlapping periods | Rejected |
| Adjacent periods | Allowed |
| Past reservations | Rejected |

### Architecture

The Rental entity acts as a DDD aggregate root.

BookingService coordinates reservation and cancellation
operations through repository abstractions.

RentalAvailabilityService provides a shared source
of availability information for fleet management
and vehicle searches.

JsonRentalRepository persists rental data and
protects against invalid or corrupted storage.

BookingController and BookingView implement the
reservation management console interface.

Dependencies are configured through the .NET
Generic Host and Dependency Injection.

### Component Relationships

```mermaid
flowchart TD
    MainMenuController --> BookingController
    BookingController --> BookingView
    BookingController --> IBookingService
    BookingController --> ICarSearchService
    IBookingService --> BookingService
    BookingService --> Rental
    BookingService --> IRentalRepository
    BookingService --> ICarRepository
    CarSearchService --> ICarAvailabilityReader
    FleetService --> ICarBookingGuard
    ICarAvailabilityReader --> RentalAvailabilityService
    ICarBookingGuard --> RentalAvailabilityService
    RentalAvailabilityService --> IRentalRepository
    IRentalRepository --> JsonRentalRepository
    JsonRentalRepository --> JSON[rentals.json]
    JsonRentalRepository --> JSON[rentals.json]
```

### Testing

- Rental aggregate invariants.
- Reservation and cancellation rules.
- Repository persistence.
- Availability and overlapping periods.
- Corrupted storage protection.
- Console view input validation.
- All 224 automated tests passed.

### Current Limitations

The application is designed for single-process execution.

Complete rental history will be implemented in Stage 6.
Vehicle pickup, return, penalties and payment completion
will be implemented in Stage 7.

## Stage 7 - Rental Lifecycle and SQLite Persistence

**Contributor: Oltean Patrik**

### Implemented functionality

- Complete rental lifecycle management.
- Vehicle pickup and return.
- Additional mileage charges.
- Late return penalties.
- Damage charges and automatic service status.
- Payment confirmation and rental closure.
- Administrative rental management MVC.
- SQLite vehicle repository.
- SQLite rental repository.
- Parameterized SQL queries.
- Atomic vehicle and rental updates.
- Transaction commit and rollback.
- Configurable storage provider.

### Rental lifecycle

Reserved -> InProgress -> Returned -> Closed

Reserved -> Cancelled

### Architecture and design principles

- Domain-Driven Design.
- Encapsulated aggregate state.
- Repository Pattern.
- Dependency Injection.
- Dependency Inversion Principle.
- Separation of concerns.
- Transactional persistence.
- Model-View-Controller architecture.

The Rental aggregate encapsulates lifecycle transitions
and financial calculations.

JSON and SQLite share the same rental reconstruction
and validation mechanism.

SQLite transactions guarantee atomic persistence of
vehicle pickup and return updates.

### Storage providers

JSON remains the default storage provider.

Run with JSON:

    dotnet run --project src/CarRental.App -- --Storage:Provider=Json

Run with SQLite:

    dotnet run --project src/CarRental.App -- --Storage:Provider=Sqlite

### Automated testing

Tests cover:

- Rental lifecycle transitions.
- Invalid business operations.
- Mileage and late return penalties.
- Damage costs.
- Payment confirmation.
- Administrative workflows.
- SQLite persistence.
- Database constraints.
- Transaction commit and rollback.

### Current limitations

- User accounts remain in JSON until Stage 8.
- JSON and SQLite datasets are independent.
- Automatic data migration is not implemented.
- Multi-instance concurrency is not fully supported.
- External payment gateway integration is not implemented.

## Stage 8 - SQLite User Persistence

Owner: Vlad. SQLite schema v2 adds Users and preserves fleet/rentals.
JSON remains the default. SQLite now uses its own user repository.
The Stage 7 JSON fallback for SQLite users is superseded.
Both providers implement the shared IRepository contract.
Password hashing and authentication services are unchanged.
Use --setup-admin with --Storage:Provider=Sqlite for a new database.
No automatic JSON account migration or historical ID reconciliation.

## Reporting and Analytics

The administrator dashboard provides:

- Monthly fleet utilization.
- Custom reporting periods.
- Revenue grouped by vehicle category.
- Revenue grouped by vehicle.
- Rental status distribution.
- Extra mileage and late return statistics.
- Damage charges and cancellation fees.

Vehicle utilization is calculated using actual rental
intervals, with overlapping intervals merged to prevent
double counting.

Confirmed payments are distinguished from cancellation
fees due in the console presentation.

## Reusable Framework Demonstration

RentalFramework.Core is demonstrated through an independent
equipment rental application.

Run the demonstration:

    dotnet run --project examples/EquipmentRental.Demo

The demonstration includes equipment availability,
rental price calculation and return operations.

## Technical Documentation

- [System architecture](docs/architecture.md)
- [UML class diagram](docs/class-diagram.md)
- [Rental lifecycle](docs/rental-lifecycle.md)
- [Database architecture](docs/database.md)
- [Reusable framework](docs/framework.md)
- [Testing strategy](docs/testing.md)
- [Design decisions](docs/design-decisions.md)
- [Team contributions](docs/contributions.md)
