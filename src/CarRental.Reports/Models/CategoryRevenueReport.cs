namespace CarRental.Reports.Models;

public sealed record CategoryRevenueReport(
    string Category,
    int CompletedRentals,
    int CancelledRentals,
    decimal BaseRevenue,
    decimal CancellationRevenue,
    decimal ExtraMileageRevenue,
    decimal LateReturnRevenue,
    decimal DamageCharges)
{
    public decimal TotalRevenue =>
        BaseRevenue +
        CancellationRevenue +
        ExtraMileageRevenue +
        LateReturnRevenue +
        DamageCharges;
}
