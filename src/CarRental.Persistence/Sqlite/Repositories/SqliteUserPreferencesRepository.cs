using CarRental.Users.Interfaces;
using CarRental.Users.Models;

namespace CarRental.Persistence.Sqlite.Repositories;

public sealed class SqliteUserPreferencesRepository
    : IUserPreferencesRepository
{
    private readonly SqliteConnectionFactory _factory;

    public SqliteUserPreferencesRepository(
        SqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public UserPreferences Get(Guid userId)
    {
        using var connection = _factory.OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Theme, Animations, CatalogLayout,
                   DefaultCategory, DefaultSort
            FROM UserPreferences
            WHERE UserId = $id;
            """;

        command.Parameters.AddWithValue(
            "$id", userId.ToString("D"));

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return new UserPreferences();

        return new UserPreferences(
            reader.GetString(0),
            reader.GetInt32(1) == 1,
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4));
    }

    public void Save(
        Guid userId,
        UserPreferences preferences)
    {
        if (userId == Guid.Empty || !preferences.IsValid())
            throw new ArgumentException("Invalid preferences.");

        using var connection = _factory.OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO UserPreferences
            (
                UserId, Theme, Animations,
                CatalogLayout, DefaultCategory, DefaultSort
            )
            VALUES
            (
                $id, $theme, $animations,
                $layout, $category, $sort
            )
            ON CONFLICT(UserId) DO UPDATE SET
                Theme = excluded.Theme,
                Animations = excluded.Animations,
                CatalogLayout = excluded.CatalogLayout,
                DefaultCategory = excluded.DefaultCategory,
                DefaultSort = excluded.DefaultSort;
            """;

        command.Parameters.AddWithValue(
            "$id", userId.ToString("D"));

        command.Parameters.AddWithValue(
            "$theme", preferences.Theme);

        command.Parameters.AddWithValue(
            "$animations", preferences.Animations ? 1 : 0);

        command.Parameters.AddWithValue(
            "$layout", preferences.CatalogLayout);

        command.Parameters.AddWithValue(
            "$category", preferences.DefaultCategory);

        command.Parameters.AddWithValue(
            "$sort", preferences.DefaultSort);

        command.ExecuteNonQuery();
    }
}
