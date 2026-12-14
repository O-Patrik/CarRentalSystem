namespace CarRental.Fleet.Models;

public sealed record CarSearchForm(
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    string? Category);
