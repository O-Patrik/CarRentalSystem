using CarRental.Shared.Contracts;

namespace CarRental.Web.ViewModels.Client;

public sealed class ClientDashboardViewModel
{
    public string Username { get; init; } = "";

    public int ActiveReservations { get; init; }

    public int TotalRentals { get; init; }

    public int CompletedRentals { get; init; }

    public decimal TotalSpent { get; init; }

    public IReadOnlyList<RentalHistoryEntry> RecentActivity
        { get; init; } = Array.Empty<RentalHistoryEntry>();
}
