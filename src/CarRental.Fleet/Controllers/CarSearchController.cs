using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Services;
using CarRental.Fleet.Views;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using RentalFramework.Core.MVC;

namespace CarRental.Fleet.Controllers;

public sealed class CarSearchController : IController
{
    private readonly ICarSearchService _service;
    private readonly CarSearchView _view;
    private readonly CategoryCatalog _catalog;
    private readonly ICurrentUser _currentUser;

    public CarSearchController(
        ICarSearchService service,
        CarSearchView view,
        CategoryCatalog catalog,
        ICurrentUser currentUser)
    {
        _service = service;
        _view = view;
        _catalog = catalog;
        _currentUser = currentUser;
    }

    public void Run()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.Role != UserRole.Client)
        {
            _view.ShowMessage("Client access required.");
            return;
        }

        try
        {
            var categories = _catalog.GetAll()
                .Select(category => category.Name)
                .ToList()
                .AsReadOnly();

            var form = _view.ReadSearchForm(categories);

            var period = new RentalPeriod(
                form.StartDate,
                form.EndDate);

            var results = _service.Search(
                period,
                form.Category);

            _view.Render(results);
        }
        catch (OperationCanceledException)
        {
            _view.ShowMessage("Search cancelled.");
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or InvalidOperationException
            or KeyNotFoundException
            or UnauthorizedAccessException
            or IOException)
        {
            _view.ShowMessage(
                $"Search failed: {exception.Message}");
        }
    }
}
