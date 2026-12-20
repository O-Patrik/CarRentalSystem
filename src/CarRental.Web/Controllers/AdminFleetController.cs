using CarRental.Fleet.Interfaces;
using CarRental.Web.ViewModels.AdminFleet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminFleetController : Controller
{
    private readonly IFleetService _fleet;

    public AdminFleetController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_fleet.GetAll());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("VehicleForm", new VehicleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(VehicleFormViewModel model)
    {
        model.IsEdit = false;

        if (!ModelState.IsValid)
            return View("VehicleForm", model);

        try
        {
            _fleet.AddCar(
                model.PlateNumber,
                model.Brand,
                model.Model,
                model.Year,
                model.Category,
                model.Kilometers);

            TempData["Success"] = "Vehicle added successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            ModelState.AddModelError("", ex.Message);

            return View("VehicleForm", model);
        }
    }

    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        try
        {
            var car = _fleet.GetById(id);

            return View("VehicleForm", new VehicleFormViewModel
            {
                Id = car.Id,
                PlateNumber = car.PlateNumber,
                Brand = car.Brand,
                Model = car.Model,
                Year = car.Year,
                Category = car.Category,
                Kilometers = car.Kilometers,
                IsEdit = true
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Guid id, VehicleFormViewModel model)
    {
        model.Id = id;
        model.IsEdit = true;

        ModelState.Remove(nameof(model.Kilometers));

        if (!ModelState.IsValid)
            return View("VehicleForm", model);

        try
        {
            _fleet.UpdateCar(
                id,
                model.PlateNumber,
                model.Brand,
                model.Model,
                model.Year,
                model.Category);

            TempData["Success"] = "Vehicle updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            ModelState.AddModelError("", ex.Message);

            return View("VehicleForm", model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(Guid id)
    {
        return ExecuteOperation(
            () => _fleet.DeleteCar(id),
            "Vehicle deleted successfully.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EnterService(Guid id)
    {
        return ExecuteOperation(
            () => _fleet.EnterService(id),
            "Vehicle moved into service.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ExitService(Guid id)
    {
        return ExecuteOperation(
            () => _fleet.ExitService(id),
            "Vehicle is available again.");
    }

    private IActionResult ExecuteOperation(
        Action operation,
        string successMessage)
    {
        try
        {
            operation();

            TempData["Success"] = successMessage;
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
