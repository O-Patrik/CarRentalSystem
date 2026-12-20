using CarRental.Shared.Enums;

namespace CarRental.Reports.Models;

public sealed record RentalStatusReport(
    RentalStatus Status,
    int Count);
