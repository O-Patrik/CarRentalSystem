using CarRental.Users.Interfaces;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Web.ViewModels.AdminClients;

namespace CarRental.Web.Services.Clients;

public sealed class AdminClientReader : IAdminClientReader
{
    private readonly IUserRepository _users;
    private readonly IRentalLifecycleService _rentals;
    private readonly ICurrentUser _currentUser;

    public AdminClientReader(
        IUserRepository users,
        IRentalLifecycleService rentals,
        ICurrentUser currentUser)
    {
        _users = users;
        _rentals = rentals;
        _currentUser = currentUser;
    }

    private void RequireAdministrator()
    {
        if (!_currentUser.IsAuthenticated ||
            !_currentUser.UserId.HasValue ||
            _currentUser.UserId.Value == Guid.Empty ||
            _currentUser.Role != UserRole.Administrator)
        {
            throw new UnauthorizedAccessException(
                "Administrator access required.");
        }
    }

    public IReadOnlyList<ClientSummary> GetClients()
    {
        RequireAdministrator();

        var rentals = _rentals.GetRentals()
            .ToLookup(r => r.ClientId);

        return _users.GetAll()
            .Where(u => u.Role == UserRole.Client)
            .Select(u => BuildSummary(
                u.Id,
                u.Username,
                rentals[u.Id].ToArray()))
            .OrderBy(u => u.Username)
            .ToArray();
    }

    public ClientDetailsViewModel? GetClient(Guid id)
    {
        RequireAdministrator();

        if (id == Guid.Empty)
            return null;

        var user = _users.FindById(id);

        if (user is null || user.Role != UserRole.Client)
            return null;

        var rentals = _rentals.GetRentals()
            .Where(r => r.ClientId == id)
            .OrderByDescending(r => r.StartDate)
            .ToArray();

        return new ClientDetailsViewModel(
            BuildSummary(user.Id, user.Username, rentals),
            rentals);
    }

    private static ClientSummary BuildSummary(
        Guid id,
        string username,
        IReadOnlyList<RentalManagementSummary> rentals)
    {
        var completed = rentals
            .Where(r => r.Status == RentalStatus.Closed)
            .ToArray();

        return new ClientSummary(
            Id: id,
            Username: username,
            TotalRentals: rentals.Count,
            CompletedRentals: completed.Length,
            CancelledRentals: rentals.Count(r =>
                r.Status == RentalStatus.Cancelled),
            ActiveRentals: rentals.Count(r =>
                r.Status == RentalStatus.Reserved ||
                r.Status == RentalStatus.InProgress ||
                r.Status == RentalStatus.Returned),
            TotalSpent: completed.Sum(r =>
                r.FinalCost ?? 0m),
            LastRental: rentals
                .Where(r => r.PickedUpAt.HasValue)
                .Select(r => r.PickedUpAt)
                .DefaultIfEmpty(null)
                .Max());
    }
}
