using System.ComponentModel.DataAnnotations;

namespace CarRental.Web.ViewModels.Account;

public sealed class RegisterViewModel
{
    [Required]
    [StringLength(32, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$")]
    public string Username { get; set; } = "";

    [Required]
    [StringLength(128, MinimumLength = 12)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
