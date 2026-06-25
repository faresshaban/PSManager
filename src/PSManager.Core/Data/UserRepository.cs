using Microsoft.Data.Sqlite;
using PSManager.Core.Models;

namespace PSManager.Core.Data;

public class UserRepository
{
    private readonly SqliteConnectionFactory _factory;

    public UserRepository(SqliteConnectionFactory factory) => _factory = factory;

    public User? GetByUsername(string username)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
SELECT Id, Username, PasswordHash, Role, CreatedAt
FROM Users WHERE Username = $username COLLATE NOCASE LIMIT 1;";
        cmd.Parameters.AddWithValue("$username", username);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public List<User> GetAll()
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, PasswordHash, Role, CreatedAt FROM Users ORDER BY Username;";

        var users = new List<User>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            users.Add(Map(reader));
        return users;
    }

    public int Create(User user)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, Role, CreatedAt)
VALUES ($username, $hash, $role, $createdAt);
SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$username", user.Username);
        cmd.Parameters.AddWithValue("$hash", user.PasswordHash);
        cmd.Parameters.AddWithValue("$role", (int)user.Role);
        cmd.Parameters.AddWithValue("$createdAt", DbConvert.DateText(user.CreatedAt));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void UpdatePassword(int userId, string passwordHash)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET PasswordHash = $hash WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$hash", passwordHash);
        cmd.Parameters.AddWithValue("$id", userId);
        cmd.ExecuteNonQuery();
    }

    private static User Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Username = r.GetString(1),
        PasswordHash = r.GetString(2),
        Role = (UserRole)r.GetInt32(3),
        CreatedAt = DbConvert.ToDate(r.GetString(4))
    };
}
