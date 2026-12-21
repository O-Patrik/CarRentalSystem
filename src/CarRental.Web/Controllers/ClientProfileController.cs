using CarRental.Users.Interfaces;
using CarRental.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "ClientOnly")]
public sealed class ClientProfileController : Controller
{
    private readonly IProfileService _profile;

    public ClientProfileController(IProfileService profile)
    {
        _profile = profile;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var profile = _profile.GetMyProfile();

        return View(new ClientProfileViewModel
        {
            Username = profile.Username,
            Role = profile.Role.ToString()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ClientProfileViewModel model)
    {
        var profile = _profile.GetMyProfile();

        model.Username = profile.Username;
        model.Role = profile.Role.ToString();

        ModelState.Remove(nameof(model.Username));
        ModelState.Remove(nameof(model.Role));

        if (!ModelState.IsValid)
            return PasswordError(model);

        try
        {
            _profile.ChangePassword(
                model.CurrentPassword,
                model.NewPassword);
        }
        catch (UnauthorizedAccessException)
        {
            ModelState.AddModelError(
                nameof(model.CurrentPassword),
                "Incorrect current password.");

            return PasswordError(model);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(
                nameof(model.NewPassword),
                ex.Message);

            return PasswordError(model);
        }

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        TempData["Success"] =
            "Password updated successfully. Please sign in again.";

        return RedirectToAction("Login", "Account");
    }

    private IActionResult PasswordError(
        ClientProfileViewModel model)
    {
        model.CurrentPassword = "";
        model.NewPassword = "";
        model.ConfirmPassword = "";

        foreach (var key in new[]
        {
            nameof(model.CurrentPassword),
            nameof(model.NewPassword),
            nameof(model.ConfirmPassword)
        })
        {
            if (ModelState.TryGetValue(key, out var entry))
            {
                entry.RawValue = null;
                entry.AttemptedValue = null;
            }
        }

        return View("Index", model);
    }
}
