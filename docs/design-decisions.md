# Architectural Design Decisions

## ADR-001: Modular monolith

A modular monolith was selected to maintain clear feature
boundaries without introducing distributed-system complexity.

## ADR-002: Repository abstraction

Business logic depends on repository interfaces.
This allows JSON, SQLite and in-memory implementations.

## ADR-003: Domain-driven rental lifecycle

Rental controls its own state transitions and cost calculations.
Invalid transitions are rejected by the domain model.

## ADR-004: Immutable value objects

Rental periods, registration numbers and mileage values
are represented by validated value objects.

## ADR-005: Generic Host

Generic Host provides centralized configuration,
dependency injection and logging.

## ADR-006: Reusable framework

Domain-independent infrastructure is extracted into
RentalFramework.Core and demonstrated in a second application.

## ADR-007: Monetary precision

Business calculations use decimal.
SQLite stores monetary values in integer minor units.

## ADR-008: Reporting semantics

Vehicle utilization uses actual pickup and return intervals.

Overlapping intervals are merged to prevent double counting.

Financial reports distinguish confirmed payments from
cancellation fees due in the console presentation.

The reporting period defaults to the previous calendar month.

Fleet availability indicators represent current vehicle state,
not historical snapshots.
