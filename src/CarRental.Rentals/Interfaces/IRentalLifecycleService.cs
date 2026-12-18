using CarRental.Rentals.Models;

namespace CarRental.Rentals.Interfaces;

public interface IRentalLifecycleService
{
    void PickUp(Guid rentalId, int mileage);

    RentalReturnResult Return(
        Guid rentalId,
        int mileage,
        bool hasDamage,
        decimal damageCost);
}
