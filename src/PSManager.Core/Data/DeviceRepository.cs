using Microsoft.Data.Sqlite;
using PSManager.Core.Models;

namespace PSManager.Core.Data;

public class DeviceRepository
{
    private readonly SqliteConnectionFactory _factory;

    public DeviceRepository(SqliteConnectionFactory factory) => _factory = factory;

    public List<Device> GetAll(bool activeOnly = false)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = activeOnly
            ? "SELECT Id, Name, Type, IsActive, CreatedAt FROM Devices WHERE IsActive = 1 ORDER BY Id;"
            : "SELECT Id, Name, Type, IsActive, CreatedAt FROM Devices ORDER BY Id;";

        var devices = new List<Device>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            devices.Add(Map(reader));
        return devices;
    }

    public Device? GetById(int id)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Type, IsActive, CreatedAt FROM Devices WHERE Id = $id LIMIT 1;";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Create(Device device)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO Devices (Name, Type, IsActive, CreatedAt)
VALUES ($name, $type, $active, $createdAt);
SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$name", device.Name);
        cmd.Parameters.AddWithValue("$type", (int)device.Type);
        cmd.Parameters.AddWithValue("$active", device.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$createdAt", DbConvert.DateText(device.CreatedAt));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(Device device)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
UPDATE Devices SET Name = $name, Type = $type, IsActive = $active WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$name", device.Name);
        cmd.Parameters.AddWithValue("$type", (int)device.Type);
        cmd.Parameters.AddWithValue("$active", device.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", device.Id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>تعطيل الجهاز (مش حذف فعلي عشان نحافظ على سجل الجلسات المرتبطة).</summary>
    public void Deactivate(int id)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Devices SET IsActive = 0 WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    private static Device Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Type = (DeviceType)r.GetInt32(2),
        IsActive = r.GetInt32(3) == 1,
        CreatedAt = DbConvert.ToDate(r.GetString(4))
    };
}
