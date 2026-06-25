using Microsoft.Data.Sqlite;
using PSManager.Core.Models;
using PSManager.Core.Security;

namespace PSManager.Core.Data;

/// <summary>إنشاء الجداول وزرع البيانات الافتراضية لأول مرة.</summary>
public class DatabaseInitializer
{
    private readonly SqliteConnectionFactory _factory;

    public DatabaseInitializer(SqliteConnectionFactory factory) => _factory = factory;

    public void Initialize()
    {
        using var connection = _factory.Open();
        CreateSchema(connection);
        SeedDefaults(connection);
    }

    private static void CreateSchema(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    Role         INTEGER NOT NULL,
    CreatedAt    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Devices (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Name      TEXT NOT NULL,
    Type      INTEGER NOT NULL,
    IsActive  INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS PriceRates (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceType INTEGER NOT NULL,
    PlayMode   INTEGER NOT NULL,
    HourlyRate TEXT NOT NULL,
    UNIQUE (DeviceType, PlayMode)
);

CREATE TABLE IF NOT EXISTS MenuItems (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    Name     TEXT NOT NULL,
    Price    TEXT NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Sessions (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceId       INTEGER NOT NULL,
    DeviceName     TEXT NOT NULL,
    DeviceType     INTEGER NOT NULL,
    PlayMode       INTEGER NOT NULL,
    StartTime      TEXT NOT NULL,
    EndTime        TEXT NULL,
    PlannedMinutes INTEGER NULL,
    HourlyRate     TEXT NOT NULL,
    Status         INTEGER NOT NULL,
    TimeCharge     TEXT NOT NULL DEFAULT '0',
    OrdersCharge   TEXT NOT NULL DEFAULT '0',
    TotalCharge    TEXT NOT NULL DEFAULT '0',
    FOREIGN KEY (DeviceId) REFERENCES Devices(Id)
);

CREATE TABLE IF NOT EXISTS Orders (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    SessionId  INTEGER NOT NULL,
    MenuItemId INTEGER NULL,
    Name       TEXT NOT NULL,
    UnitPrice  TEXT NOT NULL,
    Quantity   INTEGER NOT NULL,
    CreatedAt  TEXT NOT NULL,
    FOREIGN KEY (SessionId) REFERENCES Sessions(Id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Sessions_StartTime ON Sessions(StartTime);
CREATE INDEX IF NOT EXISTS IX_Orders_SessionId  ON Orders(SessionId);
";
        cmd.ExecuteNonQuery();
    }

    private static void SeedDefaults(SqliteConnection connection)
    {
        SeedDefaultRates(connection);
        SeedDefaultOwner(connection);
    }

    private static void SeedDefaultRates(SqliteConnection connection)
    {
        // أسعار افتراضية مبدئية (يقدر صاحب المحل يعدّلها من الإعدادات).
        var defaults = new (DeviceType type, PlayMode mode, decimal rate)[]
        {
            (DeviceType.PS4, PlayMode.Single, 15m),
            (DeviceType.PS4, PlayMode.Multi,  20m),
            (DeviceType.PS5, PlayMode.Single, 25m),
            (DeviceType.PS5, PlayMode.Multi,  30m),
        };

        foreach (var (type, mode, rate) in defaults)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
INSERT INTO PriceRates (DeviceType, PlayMode, HourlyRate)
VALUES ($type, $mode, $rate)
ON CONFLICT(DeviceType, PlayMode) DO NOTHING;";
            cmd.Parameters.AddWithValue("$type", (int)type);
            cmd.Parameters.AddWithValue("$mode", (int)mode);
            cmd.Parameters.AddWithValue("$rate", DbConvert.Money(rate));
            cmd.ExecuteNonQuery();
        }
    }

    private static void SeedDefaultOwner(SqliteConnection connection)
    {
        using var check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Users;";
        long count = (long)check.ExecuteScalar()!;
        if (count > 0)
            return;

        // مستخدم صاحب المحل الافتراضي. لازم تغيّر الباسورد من أول تشغيل.
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, Role, CreatedAt)
VALUES ($username, $hash, $role, $createdAt);";
        cmd.Parameters.AddWithValue("$username", "admin");
        cmd.Parameters.AddWithValue("$hash", PasswordHasher.Hash("admin123"));
        cmd.Parameters.AddWithValue("$role", (int)UserRole.Owner);
        cmd.Parameters.AddWithValue("$createdAt", DbConvert.DateText(DateTime.UtcNow));
        cmd.ExecuteNonQuery();
    }
}
