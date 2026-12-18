using CarRental.Shared.Contracts;
using CarRental.Rentals.Views;
using RentalFramework.Core.MVC;

namespace CarRental.Rentals.Controllers;

public sealed class RentalHistoryController : IController
{
    private readonly IRentalHistoryReader _reader;
    private readonly RentalHistoryView _view;
    public RentalHistoryController(IRentalHistoryReader reader, RentalHistoryView view)
    {
        _reader = reader;
        _view = view;
    }
    public void Run() => _view.Render(_reader.GetMyHistory());
}
