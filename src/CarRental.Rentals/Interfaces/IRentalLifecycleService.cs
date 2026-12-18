using CarRental.Rentals.Models;
using CarRental.Shared.Enums;

namespace CarRental.Rentals.Interfaces;

public interface IRentalLifecycleService
{
    void PickUp(Guid rentalId, int mileage);

    RentalReturnResult Return(
        Guid rentalId,
        int mileage,
        bool hasDamage,
        decimal damageCost);

    RentalPaymentResult Close(
        Guid rentalId,
        decimal paidAmount);

    IReadOnlyList<RentalManagementSummary> GetRentals(
        RentalStatus? status = null);
}
