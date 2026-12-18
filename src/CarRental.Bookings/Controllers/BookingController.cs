using CarRental.Bookings.Interfaces;
using CarRental.Bookings.Views;
using CarRental.Fleet.Interfaces;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using RentalFramework.Core.MVC;
using Microsoft.Extensions.Logging;

namespace CarRental.Bookings.Controllers;

public sealed class BookingController : IController
{
    private readonly IBookingService _bookings;
    private readonly ICarSearchService _search;
    private readonly BookingView _view;
    private readonly ConsoleMenu _menu;
    private readonly ICurrentUser _session;
    private readonly RentalRulesOptions _rules;
    private readonly ILogger<BookingController> _logger;

    public BookingController(
        IBookingService bookings,
        ICarSearchService search,
        BookingView view,
        ConsoleMenu menu,
        ICurrentUser session,
        RentalRulesOptions rules,
        ILogger<BookingController> logger)
    {
        _bookings = bookings;
        _search = search;
        _view = view;
        _menu = menu;
        _session = session;
        _rules = rules;
        _logger = logger;
    }

    public void Run()
    {
        if (!_session.IsAuthenticated ||
            _session.Role != UserRole.Client)
        {
            throw new UnauthorizedAccessException(
                "Client login required.");
        }

        _menu.Run("RESERVATION MANAGEMENT",
            new MenuItem[]
            {
                new("1", "Create reservation",
                    () => Execute(CreateReservation)),

                new("2", "My reservations",
                    () => Execute(ShowReservations)),

                new("3", "Cancel reservation",
                    () => Execute(CancelReservation))
            });
    }

    private void CreateReservation()
    {
        var period = _view.ReadPeriod();
        var category = _view.ReadCategory();

        var availableCars = _search.Search(
            period, category);

        var carId = _view.SelectCar(availableCars);

        if (!carId.HasValue)
            return;

        var selectedCar = availableCars.Single(
            car => car.Id == carId.Value);

        _view.ShowMessage(
            $"Vehicle: {selectedCar.Brand} " +
            $"{selectedCar.Model}");

        _view.ShowMessage(
            $"Duration: {period.Days} days");

        _view.ShowMessage(
            $"Total: {selectedCar.TotalPrice:F2} RON");

        if (!_view.Confirm("Confirm reservation?"))
            return;

        var booking = _bookings.Reserve(
            carId.Value, period);

        _view.ShowMessage(
            "Reservation created successfully.");

        _view.ShowMessage(
            $"Reservation ID: {booking.Id}");

        _view.ShowMessage(
            $"Reserved price: {booking.ReservedPrice:F2} RON");
    }

    private void ShowReservations()
    {
        _view.Render(
            _bookings.GetMyReservations());
    }

    private void CancelReservation()
    {
        var reservations =
            _bookings.GetMyReservations();

        var rentalId =
            _view.SelectReservation(reservations);

        if (!rentalId.HasValue)
            return;

        _view.ShowMessage(
            $"Free cancellation requires at least " +
            $"{_rules.FreeCancellationHours} hours " +
            "before the reservation starts.");

        _view.ShowMessage(
            "Otherwise, one daily rate is charged.");

        if (!_view.Confirm("Confirm cancellation?"))
            return;

        var result = _bookings.Cancel(rentalId.Value);

        _view.ShowMessage(
            "Reservation cancelled successfully.");

        _view.ShowMessage(
            $"Cancellation fee: " +
            $"{result.CancellationFee:F2} RON");
    }

    private void Execute(Action action)
    {
        try
        {
            if (!_session.IsAuthenticated ||
                _session.Role != UserRole.Client)
            {
                throw new UnauthorizedAccessException(
                    "Client login required.");
            }

            action();
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or InvalidOperationException
            or UnauthorizedAccessException
            or KeyNotFoundException
            or IOException)
        {
            _logger.LogWarning(
                "Booking operation failed: {ErrorType}",
                exception.GetType().Name);

            _view.ShowMessage(exception.Message);
        }
    }
}
