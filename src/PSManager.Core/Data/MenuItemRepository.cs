using Microsoft.Data.Sqlite;
using PSManager.Core.Models;

namespace PSManager.Core.Data;

public class MenuItemRepository
{
    private readonly SqliteConnectionFactory _factory;

    public MenuItemRepository(SqliteConnectionFactory factory) => _factory = factory;

    public List<MenuItem> GetAll(bool activeOnly = false)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = activeOnly
            ? "SELECT Id, Name, Price, IsActive FROM MenuItems WHERE IsActive = 1 ORDER BY Name;"
            : "SELECT Id, Name, Price, IsActive FROM MenuItems ORDER BY Name;";

        var items = new List<MenuItem>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            items.Add(Map(reader));
        return items;
    }

    public int Create(MenuItem item)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO MenuItems (Name, Price, IsActive)
VALUES ($name, $price, $active);
SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$name", item.Name);
        cmd.Parameters.AddWithValue("$price", DbConvert.Money(item.Price));
        cmd.Parameters.AddWithValue("$active", item.IsActive ? 1 : 0);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(MenuItem item)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE MenuItems SET Name = $name, Price = $price, IsActive = $active WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$name", item.Name);
        cmd.Parameters.AddWithValue("$price", DbConvert.Money(item.Price));
        cmd.Parameters.AddWithValue("$active", item.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public void Deactivate(int id)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE MenuItems SET IsActive = 0 WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    private static MenuItem Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Price = DbConvert.ToMoney(r.GetString(2)),
        IsActive = r.GetInt32(3) == 1
    };
}
