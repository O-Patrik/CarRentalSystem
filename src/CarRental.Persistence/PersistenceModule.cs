using CarRental.Persistence.Sqlite;
using CarRental.Persistence.Sqlite.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Persistence;

public static class PersistenceModule
{
    public static IServiceCollection AddSqliteInfrastructure(
        this IServiceCollection services)
    {
        services.AddSingleton<
            SqliteConnectionFactory>();

        services.AddSingleton<
            SqliteDatabaseInitializer>();

        services.AddSingleton<
            SqliteTransactionExecutor>();

        return services;
    }
}
