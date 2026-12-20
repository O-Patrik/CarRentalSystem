# Testing Strategy

The solution uses xUnit for automated testing.

## Test projects

- CarRental.Core.Tests
- CarRental.Users.Tests
- RentalFramework.Tests

## Tested functionality

- Vehicle category pricing.
- Domain value objects.
- Authentication and password hashing.
- Registration and user profiles.
- Administrator authorization.
- Reservation validation.
- Rental overlap detection.
- Cancellation fees.
- Rental lifecycle transitions.
- Extra mileage calculations.
- Late return penalties.
- Damage charges.
- JSON persistence.
- SQLite persistence and transactions.
- Vehicle utilization.
- Financial report aggregation.
- Generic framework components.

## Running all tests

    dotnet test -c Release

## Running reporting tests

    dotnet test -c Release --filter "FullyQualifiedName~Report"

## Testing principles

- Deterministic time-dependent tests.
- In-memory repositories for business logic tests.
- Isolated temporary storage for persistence tests.
- Boundary and invalid-input testing.
- Authorization testing at service level.

The current test count should be obtained from the
latest successful full test execution.
