using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using CarRental.Web.ViewModels.AdminSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminSettingsController : Controller
{
    private readonly RentalRulesOptions _rules;
    private readonly StorageOptions _storage;
    private readonly CategoryCatalog _categories;
    private readonly IWebHostEnvironment _environment;

    public AdminSettingsController(
        RentalRulesOptions rules,
        StorageOptions storage,
        CategoryCatalog categories,
        IWebHostEnvironment environment)
    {
        _rules = rules;
        _storage = storage;
        _categories = categories;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var categories = _categories.GetAll()
            .Select(c => new PricingSummary(
                c.Name,
                c.DailyRate,
                c.CalculatePrice(1),
                c.CalculatePrice(7)))
            .OrderBy(c => c.BaseDailyRate)
            .ToArray();

        return View(new AdminSettingsViewModel
        {
            Rules = _rules,
            Categories = categories,
            StorageProvider = _storage.Provider,
            RuntimeVersion = Environment.Version.ToString(),
            EnvironmentName = _environment.EnvironmentName
        });
    }
}
