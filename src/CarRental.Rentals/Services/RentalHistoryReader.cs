using CarRental.Rentals.Interfaces;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;

namespace CarRental.Rentals.Services;

public sealed class RentalHistoryReader : IRentalHistoryReader
{
    private readonly IRentalRepository _rentals;
    private readonly ICurrentUser _session;

    public RentalHistoryReader(IRentalRepository rentals, ICurrentUser session)
    {
        _rentals = rentals;
        _session = session;
    }

    public IReadOnlyList<RentalHistoryEntry> GetMyHistory()
    {
        if (!_session.IsAuthenticated || _session.Role != UserRole.Client ||
            _session.UserId is not Guid clientId || clientId == Guid.Empty)
            throw new UnauthorizedAccessException("Client login required.");

        return _rentals.FindByClientId(clientId)
            .Where(r => r.ClientId == clientId)
            .OrderByDescending(r => r.Period.StartDate)
            .ThenBy(r => r.Id)
            .Select(r => new RentalHistoryEntry(r.Id, r.PlateNumber,
                r.Period.StartDate, r.Period.EndDate, r.Status, r.FinalCost))
            .ToList().AsReadOnly();
    }
}
