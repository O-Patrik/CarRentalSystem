using CarRental.Web.Services.Clients;
using CarRental.Web.ViewModels.AdminClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "AdministratorOnly")]
public sealed class AdminClientsController : Controller
{
    private readonly IAdminClientReader _clients;

    public AdminClientsController(
        IAdminClientReader clients)
    {
        _clients = clients;
    }

    [HttpGet]
    public IActionResult Index(
        string? search,
        string? filter,
        string? sort)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var all = _clients.GetClients();

        search = search?.Trim();

        IEnumerable<ClientSummary> result = all;

        if (!string.IsNullOrWhiteSpace(search))
        {
            result = result.Where(c =>
                c.Username.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase));
        }

        result = filter switch
        {
            "active" => result.Where(c => c.IsActive),

            "returning" => result.Where(c => c.IsReturning),

            "inactive" => result.Where(c => !c.IsActive),

            "new" => result.Where(c => c.TotalRentals == 0),

            _ => result
        };

        result = sort switch
        {
            "revenue" => result
                .OrderByDescending(c => c.TotalSpent),

            "rentals" => result
                .OrderByDescending(c => c.TotalRentals),

            "recent" => result
                .OrderByDescending(c => c.LastRental),

            _ => result.OrderBy(c => c.Username)
        };

        return View(new AdminClientsViewModel
        {
            TotalClients = all.Count,

            ActiveClients = all.Count(c => c.IsActive),

            ReturningClients = all.Count(c => c.IsReturning),

            TotalRevenue = all.Sum(c => c.TotalSpent),

            Search = search,
            Filter = filter,
            Sort = sort,

            Clients = result.ToArray()
        });
    }

    [HttpGet]
    public IActionResult Details(Guid id)
    {
        if (!ModelState.IsValid || id == Guid.Empty)
            return BadRequest();

        var client = _clients.GetClient(id);

        if (client is null)
            return NotFound();

        return View(client);
    }
}
