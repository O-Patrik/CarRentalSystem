using CarRental.Users.Models;
using CarRental.Users.Services;
using CarRental.Users.Views;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Controllers;

public sealed class AdministratorSetupController : IController
{
    private readonly AdministratorSetupView _view;

    private readonly AdministratorBootstrapService _service;

    public AdministratorSetupController(
        AdministratorSetupView view,
        AdministratorBootstrapService service)
    {
        _view = view;
        _service = service;
    }

    public void Run()
    {
        var data = _view.ReadData();

        if (data is null)
            return;

        var input = data.Value;

        if (input.Password != input.Confirmation)
        {
            _view.Render(
                AdministratorSetupResult.PasswordMismatch);

            return;
        }

        var result = _service.CreateInitialAdministrator(
            input.Username,
            input.Password);

        _view.Render(result);
    }
}
