using CarRental.Fleet.Interfaces;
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
}
