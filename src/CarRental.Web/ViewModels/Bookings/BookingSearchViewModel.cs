using System.ComponentModel.DataAnnotations;
using CarRental.Fleet.Models;

namespace CarRental.Web.ViewModels.Bookings;

public sealed class BookingSearchViewModel
{
    [Required]
    [Display(Name = "Pick-up date")]
    public DateTime StartDate { get; set; }
        = DateTime.Today.AddDays(1).AddHours(10);

    [Required]
    [Display(Name = "Return date")]
    public DateTime EndDate { get; set; }
        = DateTime.Today.AddDays(4).AddHours(10);

    public string? Category { get; set; }

    public bool HasSearched { get; set; }

    public IReadOnlyList<AvailableCarSummary> Vehicles { get; set; }
        = Array.Empty<AvailableCarSummary>();
}
