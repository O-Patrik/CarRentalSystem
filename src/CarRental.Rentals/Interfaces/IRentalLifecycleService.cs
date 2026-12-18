namespace CarRental.Rentals.Interfaces;

public interface IRentalLifecycleService
{
    void PickUp(Guid rentalId, int mileage);
}
