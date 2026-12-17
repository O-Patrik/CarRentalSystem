using CarRental.Shared.Contracts;
using CarRental.Users.Interfaces;
using CarRental.Users.Views;
using RentalFramework.Core.MVC;
namespace CarRental.Users.Controllers;
public sealed class ProfileController : IController
{
private readonly IProfileService _service;
private readonly ProfileView _view;
private readonly IAuthenticationService _auth;
private readonly ConsoleMenu _menu;
public ProfileController(IProfileService service, ProfileView view,
IAuthenticationService auth, ConsoleMenu menu)
{
_service = service;
_view = view;
_auth = auth;
_menu = menu;
}
public void Run()
{
// Profile service enforces authentication even outside the menu.
_view.Render(_service.GetMyProfile());
_menu.Run("MY PROFILE", new MenuItem[]
{
new("1", "View profile", () => _view.Render(_service.GetMyProfile())),
new("2", "Change password", ChangePassword)
});
}
private void ChangePassword()
{
try
{
var data = _view.ReadPasswords();
if (data.NewPassword != data.Confirm)
{
_view.ShowMessage("Passwords do not match.");
return;
}
_service.ChangePassword(data.Current, data.NewPassword);
_auth.Logout();
_view.ShowMessage("Password changed. Log in again after going back.");
}
catch (Exception ex) when (ex is ArgumentException or
InvalidOperationException or UnauthorizedAccessException or IOException)
{
_view.ShowMessage("Password change failed: " + ex.Message);
}
}
}
