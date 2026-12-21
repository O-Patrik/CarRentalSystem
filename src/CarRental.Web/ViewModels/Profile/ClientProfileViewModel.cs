using System.ComponentModel.DataAnnotations;

namespace CarRental.Web.ViewModels.Profile;

public sealed class ClientProfileViewModel
{
    public string Username { get; set; } = "";

    public string Role { get; set; } = "";

    [Required]
    [StringLength(128)]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [StringLength(128, MinimumLength = 12)]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword),
        ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}
