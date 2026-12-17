using CarRental.Users.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;
namespace CarRental.Users.Views;
public sealed class ProfileView : IView<UserProfile>
{
private readonly IConsoleService _console;
public ProfileView(IConsoleService console) => _console = console;
public void Render(UserProfile profile)
{
_console.WriteLine("=== MY PROFILE ===");
_console.WriteLine($"Username: {profile.Username}");
_console.WriteLine($"Role: {profile.Role}");
_console.WriteLine($"User ID: {profile.Id}");
}
public (string Current, string NewPassword, string Confirm) ReadPasswords()
{
_console.Write("Current password: ");
string current = _console.ReadSecret();
_console.Write("New password: ");
string next = _console.ReadSecret();
_console.Write("Confirm password: ");
string confirm = _console.ReadSecret();
return (current, next, confirm);
}
public void ShowMessage(string message) => _console.WriteLine(message);
}
