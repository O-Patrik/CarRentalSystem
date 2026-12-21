using CarRental.Reports.Models;
using CarRental.Rentals.Models;

namespace CarRental.Web.ViewModels.AdminOverview;

public sealed class AdminOverviewViewModel
{
    public required DashboardReport Dashboard { get; init; }

    public int ActiveReservations { get; init; }
    public int ActiveRentals { get; init; }
    public int PendingPayments { get; init; }

    public required IReadOnlyList<RentalManagementSummary>
        UpcomingPickups { get; init; }

    public required IReadOnlyList<RentalManagementSummary>
        UpcomingReturns { get; init; }

    public required IReadOnlyList<RentalManagementSummary>
        RecentRentals { get; init; }

    public DateTime GeneratedAt { get; init; }
}
