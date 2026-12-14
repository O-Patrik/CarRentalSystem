using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;

namespace CarRental.TestSupport;

public sealed class FakeRentalHistoryReader
    : IRentalHistoryReader
{
    private readonly ICurrentUser _currentUser;

    private readonly Dictionary<Guid, List<RentalHistoryEntry>>
        _entries = new();

    public FakeRentalHistoryReader(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public void Add(Guid userId, RentalHistoryEntry entry)
    {
        if (!_entries.ContainsKey(userId))
            _entries[userId] = new();

        _entries[userId].Add(entry);
    }

    public IReadOnlyList<RentalHistoryEntry> GetMyHistory()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.UserId is not Guid userId ||
            _currentUser.Role != UserRole.Client)
        {
            throw new UnauthorizedAccessException();
        }

        return _entries.TryGetValue(userId, out var entries)
            ? entries.ToList().AsReadOnly()
            : Array.Empty<RentalHistoryEntry>();
    }
}
