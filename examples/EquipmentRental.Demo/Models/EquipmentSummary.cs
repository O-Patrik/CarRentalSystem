namespace EquipmentRental.Demo.Models;

public sealed record EquipmentSummary(
    Guid Id,
    string Name,
    string Category,
    decimal DailyRate,
    bool IsRented);
