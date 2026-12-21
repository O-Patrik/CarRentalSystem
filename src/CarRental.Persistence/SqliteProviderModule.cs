using CarRental.Users.Interfaces;
using CarRental.Fleet.Interfaces;
using CarRental.Rentals.Interfaces;
using CarRental.Persistence.Sqlite.Repositories;
using CarRental.Persistence.Sqlite.Transactions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CarRental.Persistence;

public static class SqliteProviderModule
{
    public static IServiceCollection AddSqliteProvider(
        this IServiceCollection services)
    {
        services.AddSqliteInfrastructure();

        services.RemoveAll<ICarRepository>();
        services.RemoveAll<IRentalRepository>();

        services.AddSingleton<SqliteCarRepository>();
        services.AddSingleton<SqliteRentalRepository>();

        services.AddSingleton<ICarRepository>(provider =>
            provider.GetRequiredService<SqliteCarRepository>());

        services.AddSingleton<IRentalRepository>(provider =>
            provider.GetRequiredService<SqliteRentalRepository>());

        services.AddSingleton<
            IRentalVehicleWriter,
            SqliteRentalVehicleWriter>();

        services.RemoveAll<IUserRepository>();
        services.AddSingleton<SqliteUserRepository>();
        services.AddSingleton<IUserRepository>(provider =>
            provider.GetRequiredService<SqliteUserRepository>());
        services.AddSingleton<
            IUserPreferencesRepository,
            SqliteUserPreferencesRepository>();

        return services;
    }
}
