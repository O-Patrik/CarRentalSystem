namespace CarRental.Web.ViewModels.Bookings;

public sealed record CheckoutViewModel(
    Guid CarId,
    string Brand,
    string Model,
    string Category,
    int Year,
    DateTime StartDate,
    DateTime EndDate,
    int RentalDays,
    decimal TotalPrice,
    string ImageUrl
);
