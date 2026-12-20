namespace EquipmentRental.Demo.Models;

public sealed record EquipmentRentalReceipt(
    string EquipmentName,
    int Days,
    decimal TotalPrice);
