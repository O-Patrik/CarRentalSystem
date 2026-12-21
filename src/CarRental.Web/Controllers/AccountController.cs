using CarRental.Web.Infrastructure.Security;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Users.Services;
using CarRental.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Web.Controllers;

public sealed class AccountController : Controller
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IRegistrationService _registration;

    public AccountController(
        IUserRepository users,
        IPasswordHasher hasher,
        IRegistrationService registration)
    {
        _users = users;
        _hasher = hasher;
        _registration = registration;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("LoginProtection")]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
            return View(model);

        var user = _users.FindByUsername(
            model.Username.Trim());

        if (user is null ||
            !_hasher.Verify(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(ClaimTypes.Name,
                user.Username),

            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(
                SessionFingerprint.ClaimType,
                SessionFingerprint.Create(user.PasswordHash))
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = true
            });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl)
            && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
            return View(model);

        var result = _registration.Register(
            model.Username,
            model.Password);

        if (result.ToString() == "Success")
        {
            TempData["Success"] =
                "Account created. You can now sign in.";

            return RedirectToAction(nameof(Login));
        }

        string message = result.ToString() switch
        {
            "InvalidUsername" => "Invalid username.",
            "InvalidPassword" => "Invalid password.",
            "UsernameAlreadyExists" => "Username unavailable.",
            "AlreadyAuthenticated" => "Already signed in.",
            _ => "Registration failed."
        };

        ModelState.AddModelError(string.Empty, message);

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;

        return View();
    }
}
