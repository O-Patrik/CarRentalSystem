# System Architecture

CarRentalSystem is a modular monolith built with C# and .NET.

## Architectural overview

```mermaid
flowchart TD
    APP[CarRental.App]
    APP --> USERS[Users]
    APP --> FLEET[Fleet]
    APP --> BOOKINGS[Bookings]
    APP --> RENTALS[Rentals]
    APP --> REPORTS[Reports]
    APP --> PERSISTENCE[Persistence]

    BOOKINGS --> FLEET
    BOOKINGS --> RENTALS
    RENTALS --> FLEET
    REPORTS --> RENTALS
    REPORTS --> FLEET

    USERS --> SHARED[Shared]
    FLEET --> SHARED
    BOOKINGS --> SHARED
    RENTALS --> SHARED
    REPORTS --> SHARED

    PERSISTENCE --> USERS
    PERSISTENCE --> FLEET
    PERSISTENCE --> RENTALS

    SHARED --> FRAMEWORK[RentalFramework.Core]
    DEMO[EquipmentRental.Demo] --> FRAMEWORK

Diagrama va arăta aproximativ astfel:

<svg viewBox="0 0 360 295" width="100%">
  <rect x="108" y="5" width="144" height="32" rx="6" fill="#466a98"/>
  <text x="180" y="25" fill="#ffffff" fontSize="12" textAnchor="middle">CarRental.App</text>
  <path d="M180 37 V55 M32 55 H328" fill="none" stroke="currentColor" opacity=".55"/>
  {#each ["Users","Fleet","Bookings","Rentals","Reports"] as n,i}
    <path d={`M${32+i*74} 55 V75`} stroke="currentColor" opacity=".55"/>
    <rect x={i*74} y="75" width="64" height="35" rx="4" fill="#7196b8" fillOpacity=".18" stroke="#7196b8"/>
    <text x={32+i*74} y="96" fontSize="10" textAnchor="middle" fill="currentColor">{n}</text>
    <path d={`M${32+i*74} 110 V129`} stroke="currentColor" opacity=".55"/>
  {/each}
  <path d="M32 129 H328 M180 129 V148" stroke="currentColor" fill="none" opacity=".55"/>
  <rect x="108" y="148" width="144" height="32" rx="5" fill="#7196b8" fillOpacity=".18" stroke="#7196b8"/>
  <text x="180" y="168" textAnchor="middle" fontSize="12" fill="currentColor">Shared</text>
  <path d="M180 180 V210" stroke="currentColor" opacity=".55"/>
  <rect x="75" y="210" width="210" height="36" rx="5" fill="#466a98"/>
  <text x="180" y="232" textAnchor="middle" fontSize="12" fill="#ffffff">RentalFramework.Core</text>
  <path d="M180 266 V246" stroke="currentColor" opacity=".55"/>
  <rect x="96" y="266" width="168" height="27" rx="5" fill="#7196b8" fillOpacity=".18" stroke="#7196b8"/>
  <text x="180" y="283" fontSize="11" fill="currentColor" textAnchor="middle">EquipmentRental.Demo</text>
</svg>

## 9.8.3 — Diagrama UML a claselor

Documentăm principalele relații OOP: moștenire, compoziție, implementarea interfețelor și dependențele.

````powershell
& {
    @'
# Domain Class Diagram

The following diagram presents the main domain classes
and selected application services.

```mermaid
classDiagram
    class Car {
        +Guid Id
        +LicensePlate PlateNumber
        +string Brand
        +string Model
        +CarCategory Category
        +Mileage Mileage
        +CarStatus Status
        +CalculatePrice(days) decimal
        +EnterService()
        +ExitService()
        +MarkRented()
        +CompleteRental()
    }

    class CarCategory {
        <<abstract>>
        +string Name
        +decimal DailyRate
        +CalculatePrice(days) decimal
    }

    class EconomicCategory
    class SuvCategory
    class PremiumCategory

    class LicensePlate {
        +string Value
    }

    class Mileage {
        +int Kilometers
    }

    class RentalPeriod {
        +DateTimeOffset StartDate
        +DateTimeOffset EndDate
        +int Days
        +Overlaps(period) bool
    }

    class Rental {
        +Guid Id
        +Guid ClientId
        +Guid CarId
        +RentalPeriod Period
        +RentalStatus Status
        +decimal ReservedPrice
        +decimal FinalCost
        +Cancel()
        +PickUp()
        +Return()
        +Close()
    }

    class User {
        +Guid Id
        +string Username
        +string PasswordHash
        +UserRole Role
        +ChangePasswordHash()
    }

    class IReportService {
        <<interface>>
        +GetDashboard()
        +GetVehicleUsage()
        +GetCategoryRevenue()
        +GetVehicleRevenue()
        +GetRentalStatusDistribution()
    }

    class ReportService
    class VehicleUsageCalculator
    class FleetUsageReportBuilder
    class RevenueReportCalculator

    class ICarRepository {
        <<interface>>
    }

    class IRentalRepository {
        <<interface>>
    }

    class JsonCarRepository
    class SqliteCarRepository
    class JsonRentalRepository
    class SqliteRentalRepository

    CarCategory <|-- EconomicCategory
    CarCategory <|-- SuvCategory
    CarCategory <|-- PremiumCategory

    Car *-- LicensePlate
    Car *-- Mileage
    Car --> CarCategory

    Rental *-- RentalPeriod
    Rental ..> Car : CarId
    Rental ..> User : ClientId

    IReportService <|.. ReportService

    ReportService --> FleetUsageReportBuilder
    ReportService --> RevenueReportCalculator
    FleetUsageReportBuilder --> VehicleUsageCalculator

    ReportService --> ICarRepository
    ReportService --> IRentalRepository

    ICarRepository <|.. JsonCarRepository
    ICarRepository <|.. SqliteCarRepository

    IRentalRepository <|.. JsonRentalRepository
    IRentalRepository <|.. SqliteRentalRepository

## 9.8.4 — Diagrama ciclului de viață al unei închirieri

Aceasta este una dintre cele mai importante diagrame pentru prezentarea proiectului.

<box border radius="lg" padding={3}>
  <svg viewBox="0 0 340 280" width="100%">
    <circle cx="110" cy="12" r="7" fill="currentColor"/>
    <path d="M110 19 V38 M106 33 L110 38 L114 33" stroke="currentColor" fill="none"/>
    <rect x="45" y="38" width="130" height="36" rx="6" fill="#d9a441" fillOpacity=".18" stroke="#d9a441"/>
    <text x="110" y="60" fontSize="12" fill="currentColor" textAnchor="middle">Reserved</text>
    <path d="M175 56 H220 M215 52 L220 56 L215 60" stroke="currentColor" fill="none"/>
    <text x="197" y="47" textAnchor="middle" fontSize="9" fill="currentColor">Cancel</text>
    <rect x="220" y="38" width="112" height="36" rx="6" fill="#dc5555" fillOpacity=".15" stroke="#dc5555"/>
    <text x="276" y="60" fontSize="12" fill="currentColor" textAnchor="middle">Cancelled</text>
    <path d="M110 74 V109 M106 104 L110 109 L114 104" stroke="currentColor" fill="none"/>
    <text x="122" y="95" fontSize="10" fill="currentColor">PickUp()</text>
    <rect x="45" y="109" width="130" height="36" rx="6" fill="#5288c4" fillOpacity=".18" stroke="#5288c4"/>
    <text x="110" y="131" fontSize="12" fill="currentColor" textAnchor="middle">InProgress</text>
    <path d="M110 145 V180 M106 175 L110 180 L114 175" stroke="currentColor" fill="none"/>
    <text x="122" y="166" fontSize="10" fill="currentColor">Return()</text>
    <rect x="45" y="180" width="130" height="36" rx="6" fill="#8b77c0" fillOpacity=".18" stroke="#8b77c0"/>
    <text x="110" y="202" fontSize="12" fill="currentColor" textAnchor="middle">Returned</text>
    <path d="M110 216 V244 M106 239 L110 244 L114 239" stroke="currentColor" fill="none"/>
    <text x="122" y="233" fontSize="10" fill="currentColor">Close() / Payment</text>
    <rect x="45" y="244" width="130" height="32" rx="6" fill="#16a34a" fillOpacity=".16" stroke="#16a34a"/>
    <text x="110" y="264" fontSize="12" fill="currentColor" textAnchor="middle">Closed</text>
  </svg>
</box>

````powershell
& {
    @'
# Rental Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Reserved

    Reserved --> Cancelled : Cancel
    Reserved --> InProgress : PickUp

    InProgress --> Returned : Return
    Returned --> Closed : Confirm payment

    Cancelled --> [*]
    Closed --> [*]
```

## Business rules

- Rental duration: 1 to 30 days.
- Maximum two active rentals per client.
- Reservations cannot start in the past.
- Cancellation is free at least 48 hours before pickup.
- Late cancellation costs one base daily rate.
- Included mileage: 300 km per reserved day.
- Extra mileage: 0.50 RON per kilometer.
- Late return: 1.5 times the daily rate per started late day.
- Damaged vehicles are transferred to service.
- Payment confirmation closes the rental.

Invalid state transitions are rejected by the Rental aggregate.

## Final cost

Final cost = reserved price + extra mileage
             + late return penalties + damage charges.

Cancelled and Closed are terminal states.
