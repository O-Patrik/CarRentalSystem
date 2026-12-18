using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Views;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.MVC;

namespace CarRental.Rentals.Controllers;

public sealed class RentalManagementController
    : IController
{
    private readonly IRentalLifecycleService _service;
    private readonly RentalManagementView _view;
    private readonly ConsoleMenu _menu;
    private readonly ICurrentUser _session;
    private readonly ILogger<RentalManagementController> _logger;

    public RentalManagementController(
        IRentalLifecycleService service,
        RentalManagementView view,
        ConsoleMenu menu,
        ICurrentUser session,
        ILogger<RentalManagementController> logger)
    {
        _service = service;
        _view = view;
        _menu = menu;
        _session = session;
        _logger = logger;
    }

    public void Run()
    {
        RequireAdministrator();

        _menu.Run(
            "RENTAL MANAGEMENT",
            new MenuItem[]
            {
                new("1", "List all rentals",
                    () => Execute(() => ListRentals())),

                new("2", "Reserved rentals",
                    () => Execute(() =>
                        ListRentals(RentalStatus.Reserved))),

                new("3", "Active rentals",
                    () => Execute(() =>
                        ListRentals(RentalStatus.InProgress))),

                new("4", "Returned rentals",
                    () => Execute(() =>
                        ListRentals(RentalStatus.Returned))),

                new("5", "Pick up vehicle",
                    () => Execute(PickUp)),

                new("6", "Return vehicle",
                    () => Execute(ReturnVehicle)),

                new("7", "Confirm payment",
                    () => Execute(ConfirmPayment)),

                new("8", "Closed rentals",
                    () => Execute(() =>
                        ListRentals(RentalStatus.Closed))),

                new("9", "Cancelled rentals",
                    () => Execute(() =>
                        ListRentals(RentalStatus.Cancelled)))
            });
    }

    private void ListRentals(
        RentalStatus? status = null)
    {
        _view.Render(
            _service.GetRentals(status));
    }

    private void PickUp()
    {
        var rental = _view.SelectRental(
            _service.GetRentals(RentalStatus.Reserved));

        if (rental is null)
            return;

        if (rental.CurrentVehicleMileage.HasValue)
            _view.ShowMessage(
                $"Recorded mileage: " +
                $"{rental.CurrentVehicleMileage} km");

        var mileage = _view.ReadMileage(
            "Pickup mileage");

        if (!_view.Confirm("Confirm vehicle pickup?"))
            return;

        _service.PickUp(rental.Id, mileage);

        _view.ShowMessage(
            "Vehicle picked up successfully.");

        _view.ShowMessage(
            "Rental status: InProgress");

        _view.ShowMessage(
            "Vehicle status: Rented");
    }

    private void ReturnVehicle()
    {
        var rental = _view.SelectRental(
            _service.GetRentals(RentalStatus.InProgress));

        if (rental is null)
            return;

        _view.ShowMessage(
            $"Pickup mileage: {rental.PickupMileage} km");

        int mileage = _view.ReadMileage(
            "Return mileage");

        bool hasDamage = _view.ReadDamage();

        decimal damageCost = hasDamage
            ? _view.ReadAmount("Damage cost")
            : 0m;

        if (!_view.Confirm("Confirm vehicle return?"))
            return;

        var result = _service.Return(
            rental.Id,
            mileage,
            hasDamage,
            damageCost);

        _view.RenderReturnResult(result);
    }

    private void ConfirmPayment()
    {
        var rental = _view.SelectRental(
            _service.GetRentals(RentalStatus.Returned));

        if (rental is null)
            return;

        if (!rental.FinalCost.HasValue)
            throw new InvalidOperationException(
                "Final cost is missing.");

        _view.ShowMessage(
            $"Amount due: {rental.FinalCost.Value:F2} RON");

        decimal paidAmount =
            _view.ReadAmount("Paid amount");

        if (!_view.Confirm("Confirm received payment?"))
            return;

        var result = _service.Close(
            rental.Id,
            paidAmount);

        _view.RenderPaymentResult(result);
    }

    private void RequireAdministrator()
    {
        if (!_session.IsAuthenticated ||
            _session.Role != UserRole.Administrator ||
            !_session.UserId.HasValue ||
            _session.UserId.Value == Guid.Empty)
            throw new UnauthorizedAccessException(
                "Administrator login required.");
    }

    private void Execute(Action action)
    {
        try
        {
            RequireAdministrator();
            action();
        }
        catch (OperationCanceledException)
        {
            _view.ShowMessage("Operation cancelled.");
        }
        catch (Exception exception) when (
            exception is ArgumentException ||
            exception is InvalidOperationException ||
            exception is UnauthorizedAccessException ||
            exception is KeyNotFoundException ||
            exception is IOException)
        {
            _logger.LogWarning(
                "Rental operation failed: {ErrorType}.",
                exception.GetType().Name);

            _view.ShowMessage(exception.Message);
        }
    }
}
