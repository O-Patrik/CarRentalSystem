namespace CarRental.Shared.Contracts;

public interface IRentalHistoryReader
{
    IReadOnlyList<RentalHistoryEntry> GetMyHistory();
}
