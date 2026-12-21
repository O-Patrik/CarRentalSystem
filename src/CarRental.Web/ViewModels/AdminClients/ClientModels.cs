using CarRental.Rentals.Models;

namespace CarRental.Web.ViewModels.AdminClients;

public sealed record ClientSummary(
    Guid Id,
    string Username,
    int TotalRentals,
    int CompletedRentals,
    int CancelledRentals,
    int ActiveRentals,
    decimal TotalSpent,
    DateTimeOffset? LastRental)
{
    public bool IsReturning => CompletedRentals >= 2;

    public bool IsActive => ActiveRentals > 0;
}

public sealed record ClientDetailsViewModel(
    ClientSummary Client,
    IReadOnlyList<RentalManagementSummary> Rentals);

public sealed class AdminClientsViewModel
{
    public int TotalClients { get; init; }
    public int ActiveClients { get; init; }
    public int ReturningClients { get; init; }

    public decimal TotalRevenue { get; init; }

    public string? Search { get; init; }
    public string? Filter { get; init; }
    public string? Sort { get; init; }

    public required IReadOnlyList<ClientSummary>
        Clients { get; init; }
}
