using Microsoft.Data.Sqlite;
using Mestnyy.Models;

namespace Mestnyy.Favorites;

public class SqliteFavoritesStore : IFavoritesStore
{
    private const string CreateTableSql = """
        CREATE TABLE IF NOT EXISTS favorites (
            user_id INTEGER NOT NULL,
            name_key TEXT NOT NULL,
            name TEXT NOT NULL,
            category TEXT NOT NULL,
            description TEXT NOT NULL,
            address TEXT NOT NULL,
            lat REAL NOT NULL,
            lon REAL NOT NULL,
            added_at TEXT \NOT NULL,
            PRIMARY KEY (user_id, name_key)
        )
        """;

    private readonly string _connectionString;

    public SqliteFavoritesStore(string databasePath)
    {
        var fullPath = Path.GetFullPath(databasePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connectionString = new SqliteConnectionStringBuilder { DataSource = fullPath }.ToString();
        CreateTable();
    }

    public async Task<IReadOnlyList<Place>> GetAllAsync(long userId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT name, category, description, address, lat, lon
            FROM favorites
            WHERE user_id = $user_id
            ORDER BY added_at, rowid
            """;
        command.Parameters.AddWithValue("$user_id", userId);

        var places = new List<Place>();
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            places.Add(new Place(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetDouble(4),
                reader.GetDouble(5)));
        }

        return places;
    }

    public async Task<bool> AddAsync(long userId, Place place)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO favorites
                (user_id, name_key, name, category, description, address, lat, lon, added_at)
            VALUES
                ($user_id, $name_key, $name, $category, $description, $address, $lat, $lon, $added_at)
            ON CONFLICT (user_id, name_key) DO NOTHING
            """;
        command.Parameters.AddWithValue("$user_id", userId);
        command.Parameters.AddWithValue("$name_key", NameKey(place.Name));
        command.Parameters.AddWithValue("$name", place.Name);
        command.Parameters.AddWithValue("$category", place.Category);
        command.Parameters.AddWithValue("$description", place.Description);
        command.Parameters.AddWithValue("$address", place.Address);
        command.Parameters.AddWithValue("$lat", place.Lat);
        command.Parameters.AddWithValue("$lon", place.Lon);
        command.Parameters.AddWithValue("$added_at", DateTime.UtcNow.ToString("O"));

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> RemoveAsync(long userId, string placeName)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM favorites
            WHERE user_id = $user_id AND name_key = $name_key
            """;
        command.Parameters.AddWithValue("$user_id", userId);
        command.Parameters.AddWithValue("$name_key", NameKey(placeName));

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private void CreateTable()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = CreateTableSql;
        command.ExecuteNonQuery();
    }

    private static string NameKey(string name)
    {
        return name.ToLowerInvariant();
    }
}
