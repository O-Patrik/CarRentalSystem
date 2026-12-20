using System.ComponentModel.DataAnnotations;

namespace CarRental.Web.ViewModels.Account;

public sealed class LoginViewModel
{
    [Required]
    [StringLength(32)]
    public string Username { get; set; } = "";

    [Required]
    [StringLength(128)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
