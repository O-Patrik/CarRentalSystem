using System.ComponentModel.DataAnnotations;

namespace CarRental.Web.ViewModels.AdminFleet;

public sealed class VehicleFormViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "License plate")]
    public string PlateNumber { get; set; } = "";

    [Required]
    [StringLength(50)]
    public string Brand { get; set; } = "";

    [Required]
    [StringLength(80)]
    public string Model { get; set; } = "";

    [Range(1900, 2100)]
    public int Year { get; set; } = DateTime.UtcNow.Year;

    [Required]
    [RegularExpression("^(Economic|SUV|Premium)$")]
    public string Category { get; set; } = "Economic";

    [Range(0, int.MaxValue)]
    public int Kilometers { get; set; }

    public bool IsEdit { get; set; }
}
