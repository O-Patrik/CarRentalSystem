using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarRental.Bookings.Interfaces;
using CarRental.Shared.Enums;
using CarRental.Web.ViewModels.Client;
using CarRental.Shared.Contracts;

namespace CarRental.Web.Controllers;

[Authorize(Policy = "ClientOnly")]
public sealed class ClientController : Controller
{
    private readonly IRentalHistoryReader _history;
    private readonly IBookingService _bookings;

    public ClientController(
        IRentalHistoryReader history,
        IBookingService bookings)
    {
        _history = history;
        _bookings = bookings;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var history = _history.GetMyHistory();
        var reservations = _bookings.GetMyReservations();

        var model = new ClientDashboardViewModel
        {
            Username = User.Identity?.Name ?? "Client",

            ActiveReservations = reservations.Count,

            TotalRentals = history.Count,

            CompletedRentals = history.Count(
                x => x.Status == RentalStatus.Closed),

            TotalSpent = history
                .Where(x => x.Status == RentalStatus.Closed)
                .Sum(x => x.FinalCost ?? 0m),

            RecentActivity = history
                .OrderByDescending(x => x.StartDate)
                .Take(5)
                .ToArray()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult History()
    {
        return View(_history.GetMyHistory()
            .OrderByDescending(x => x.StartDate)
            .ToArray());
    }
}
