using Microsoft.AspNetCore.Authentication.Cookies;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Web.Infrastructure.Security;

namespace CarRental.Web.Infrastructure.DependencyInjection;

public static class WebSecurityExtensions
{
    public static IServiceCollection AddWebSecurity(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<SessionValidationEvents>();

        services.AddScoped<ICurrentUser, WebCurrentUser>();

        services.AddAuthentication(
            CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.EventsType = typeof(SessionValidationEvents);
                options.Cookie.Name = "CarRental.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy =
                    CookieSecurePolicy.Always;

                options.Cookie.SameSite =
                    SameSiteMode.Lax;

                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                options.ExpireTimeSpan =
                    TimeSpan.FromMinutes(30);

                options.SlidingExpiration = true;
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdministratorOnly", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireRole(
                    UserRole.Administrator.ToString());
            });

                        options.AddPolicy("PersonalPreferences", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireRole(
                    UserRole.Client.ToString(),
                    UserRole.Administrator.ToString());
            });

            options.AddPolicy("ClientOnly", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireRole(
                    UserRole.Client.ToString());
            });
        });

        return services;
    }
}
