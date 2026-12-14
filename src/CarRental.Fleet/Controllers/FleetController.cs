using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Services;
using CarRental.Fleet.Views;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using RentalFramework.Core.MVC;

namespace CarRental.Fleet.Controllers;

public sealed class FleetController : IController
{
    private readonly IFleetService _service;
    private readonly FleetView _view;
    private readonly ConsoleMenu _menu;
    private readonly CategoryCatalog _catalog;
    private readonly ICurrentUser _currentUser;

    public FleetController(
        IFleetService service,
        FleetView view,
        ConsoleMenu menu,
        CategoryCatalog catalog,
        ICurrentUser currentUser)
    {
        _service = service;
        _view = view;
        _menu = menu;
        _catalog = catalog;
        _currentUser = currentUser;
    }

    public void Run()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.Role != UserRole.Administrator)
        {
            _view.ShowMessage(
                "Administrator access required.");

            return;
        }

        var items = new MenuItem[]
        {
            new("1", "List vehicles",
                () => Execute(ListCars)),

            new("2", "Add vehicle",
                () => Execute(AddCar)),

            new("3", "Update vehicle",
                () => Execute(UpdateCar)),

            new("4", "Delete vehicle",
                () => Execute(DeleteCar)),

            new("5", "Send vehicle to service",
                () => Execute(EnterService)),

            new("6", "Complete vehicle service",
                () => Execute(ExitService))
        };

        _menu.Run("ADMINISTRATOR - FLEET MANAGEMENT", items);
    }

    private IReadOnlyList<string> GetCategoryNames()
    {
        return _catalog.GetAll()
            .Select(category => category.Name)
            .ToList()
            .AsReadOnly();
    }

    private void ListCars()
    {
        _view.Render(_service.GetAll());
    }

    private void AddCar()
    {
        var form = _view.ReadCarForm(
            GetCategoryNames(), true);

        var car = _service.AddCar(
            form.PlateNumber,
            form.Brand,
            form.Model,
            form.Year,
            form.Category,
            form.Kilometers!.Value);

        _view.ShowMessage(
            $"Vehicle {car.PlateNumber} added successfully.");
    }

    private void UpdateCar()
    {
        var id = _view.SelectCar(_service.GetAll());

        if (id is null)
            return;

        var form = _view.ReadCarForm(
            GetCategoryNames(), false);

        _service.UpdateCar(
            id.Value,
            form.PlateNumber,
            form.Brand,
            form.Model,
            form.Year,
            form.Category);

        _view.ShowMessage(
            "Vehicle updated successfully.");
    }

    private void DeleteCar()
    {
        var id = _view.SelectCar(_service.GetAll());

        if (id is null)
            return;

        if (!_view.Confirm("Delete selected vehicle?"))
            return;

        _service.DeleteCar(id.Value);

        _view.ShowMessage(
            "Vehicle deleted successfully.");
    }

    private void EnterService()
    {
        var id = _view.SelectCar(_service.GetAll());

        if (id is null)
            return;

        _service.EnterService(id.Value);

        _view.ShowMessage(
            "Vehicle entered service.");
    }

    private void ExitService()
    {
        var id = _view.SelectCar(_service.GetAll());

        if (id is null)
            return;

        _service.ExitService(id.Value);

        _view.ShowMessage(
            "Vehicle service completed.");
    }

    private void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (OperationCanceledException)
        {
            _view.ShowMessage("Operation cancelled.");
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or InvalidOperationException
            or KeyNotFoundException
            or UnauthorizedAccessException
            or IOException)
        {
            _view.ShowMessage(
                $"Operation failed: {exception.Message}");
        }
    }
}
