using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "PersonalPreferences")]
public sealed class ClientSettingsController : Controller
{
    private readonly IUserPreferencesService _preferences;

    public ClientSettingsController(
        IUserPreferencesService preferences)
    {
        _preferences = preferences;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_preferences.GetCurrent());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(
        string theme,
        bool animations,
        string catalogLayout,
        string defaultCategory,
        string defaultSort)
    {
        var preferences = new UserPreferences(
            theme,
            animations,
            catalogLayout,
            defaultCategory,
            defaultSort);

        if (!ModelState.IsValid || !preferences.IsValid())
            return BadRequest("Invalid preferences.");

        _preferences.SaveCurrent(preferences);

        TempData["Success"] =
            "Your preferences have been saved.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        _preferences.ResetCurrent();

        TempData["Success"] =
            "Default preferences restored.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleTheme(
        [FromServices] CarRental.Users.Interfaces.IUserPreferencesService preferences,
        string? returnUrl)
    {
        var current = preferences.GetCurrent();

        var updated = current with
        {
            Theme = current.Theme == "Dark" ? "Light" : "Dark"
        };

        preferences.SaveCurrent(updated);

        if (!string.IsNullOrWhiteSpace(returnUrl)
            && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
