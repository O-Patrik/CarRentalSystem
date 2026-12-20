using EquipmentRental.Demo.Services;
using EquipmentRental.Demo.Views;
using RentalFramework.Core.MVC;

namespace EquipmentRental.Demo.Controllers;

public sealed class EquipmentController : IController
{
    private readonly EquipmentService _service;
    private readonly EquipmentView _view;
    private readonly ConsoleMenu _menu;

    public EquipmentController(
        EquipmentService service,
        EquipmentView view,
        ConsoleMenu menu)
    {
        _service = service;
        _view = view;
        _menu = menu;
    }

    public void Run()
    {
        _menu.Run(
            "EQUIPMENT RENTAL DEMO",
            new MenuItem[]
            {
                new("1", "All equipment",
                    () => Safe(() =>
                        _view.Render(_service.GetAll()))),

                new("2", "Available equipment",
                    () => Safe(() =>
                        _view.Render(_service.GetAll(true)))),

                new("3", "Rent equipment",
                    () => Safe(Rent)),

                new("4", "Return equipment",
                    () => Safe(Return))
            });
    }

    private void Rent()
    {
        var available = _service.GetAll(true);

        var id = _view.Select(available);

        if (!id.HasValue)
            return;

        var days = _view.ReadDays();

        if (!days.HasValue)
            return;

        var receipt = _service.Rent(
            id.Value, days.Value);

        _view.RenderReceipt(receipt);
    }

    private void Return()
    {
        var rented = _service.GetAll()
            .Where(e => e.IsRented)
            .ToList();

        var id = _view.Select(rented);

        if (!id.HasValue)
            return;

        _service.Return(id.Value);

        _view.ShowMessage(
            "Equipment returned successfully.");
    }

    private void Safe(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            _view.ShowMessage(ex.Message);
        }
    }
}
