using CarRental.Shared.Configuration;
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
        services.AddSingleton<JsonUserRepository>();
services.AddSingleton<IUserRepository>(provider =>
{
var options = provider.GetRequiredService<StorageOptions>();
return options.Provider.Trim().ToUpperInvariant() switch
{
"JSON" => provider.GetRequiredService<JsonUserRepository>(),
_ => throw new InvalidOperationException(
$"Unsupported user storage: {options.Provider}")
};
});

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

        services.AddTransient<IProfileService, ProfileService>();
services.AddTransient<ProfileView>();
services.AddTransient<ProfileController>();
return services;
    }
}



