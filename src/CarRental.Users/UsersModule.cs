using CarRental.Shared.Contracts;
using CarRental.Users.Controllers;
using CarRental.Users.Interfaces;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using CarRental.Users.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Users;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(
        this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, UserRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        services.AddSingleton<CurrentUser>();

        services.AddSingleton<ICurrentUser>(provider =>
            provider.GetRequiredService<CurrentUser>());

        services.AddSingleton<
            IAuthenticationService, AuthenticationService>();

        services.AddSingleton<
            IRegistrationService, RegistrationService>();

        services.AddTransient<LoginView>();
        services.AddTransient<RegisterView>();

        services.AddTransient<LoginController>();
        services.AddTransient<RegisterController>();

        services.AddSingleton<AdministratorBootstrapService>();

        services.AddTransient<AdministratorSetupView>();

        services.AddTransient<AdministratorSetupController>();

        return services;
    }
}

