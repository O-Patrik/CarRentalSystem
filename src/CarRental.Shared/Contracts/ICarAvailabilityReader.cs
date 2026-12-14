using CarRental.Shared.ValueObjects;

namespace CarRental.Shared.Contracts;

public interface ICarAvailabilityReader
{
    bool HasOverlap(
        Guid carId,
        RentalPeriod period);
}
