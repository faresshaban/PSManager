using Microsoft.Data.Sqlite;
using PSManager.Core.Models;

namespace PSManager.Core.Data;

public class SessionRepository
{
    private readonly SqliteConnectionFactory _factory;

    public SessionRepository(SqliteConnectionFactory factory) => _factory = factory;

    public int Create(GameSession session)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO Sessions
    (DeviceId, DeviceName, DeviceType, PlayMode, StartTime, EndTime,
     PlannedMinutes, HourlyRate, Status, TimeCharge, OrdersCharge, TotalCharge)
VALUES
    ($deviceId, $deviceName, $deviceType, $playMode, $startTime, $endTime,
     $plannedMinutes, $hourlyRate, $status, $timeCharge, $ordersCharge, $totalCharge);
SELECT last_insert_rowid();";
        BindSession(cmd, session);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(GameSession session)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
UPDATE Sessions SET
    DeviceId = $deviceId, DeviceName = $deviceName, DeviceType = $deviceType,
    PlayMode = $playMode, StartTime = $startTime, EndTime = $endTime,
    PlannedMinutes = $plannedMinutes, HourlyRate = $hourlyRate, Status = $status,
    TimeCharge = $timeCharge, OrdersCharge = $ordersCharge, TotalCharge = $totalCharge
WHERE Id = $id;";
        BindSession(cmd, session);
        cmd.Parameters.AddWithValue("$id", session.Id);
        cmd.ExecuteNonQuery();
    }

    public GameSession? GetById(int id)
    {
        using var connection = _factory.Open();
        GameSession? session;
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = SelectColumns + " WHERE Id = $id LIMIT 1;";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = cmd.ExecuteReader();
            session = reader.Read() ? Map(reader) : null;
        }
        if (session is not null)
            session.Orders = LoadOrders(connection, session.Id);
        return session;
    }

    public List<GameSession> GetActive()
    {
        using var connection = _factory.Open();
        var sessions = ReadSessions(connection,
            SelectColumns + " WHERE Status = $status ORDER BY StartTime;",
            cmd => cmd.Parameters.AddWithValue("$status", (int)SessionStatus.Active));
        foreach (var s in sessions)
            s.Orders = LoadOrders(connection, s.Id);
        return sessions;
    }

    public GameSession? GetActiveByDevice(int deviceId)
    {
        using var connection = _factory.Open();
        var sessions = ReadSessions(connection,
            SelectColumns + " WHERE Status = $status AND DeviceId = $deviceId LIMIT 1;",
            cmd =>
            {
                cmd.Parameters.AddWithValue("$status", (int)SessionStatus.Active);
                cmd.Parameters.AddWithValue("$deviceId", deviceId);
            });
        var session = sessions.FirstOrDefault();
        if (session is not null)
            session.Orders = LoadOrders(connection, session.Id);
        return session;
    }

    /// <summary>كل الجلسات اللي بدأت في النطاق الزمني [startUtc, endUtc) — يُستخدم في السجل اليومي.</summary>
    public List<GameSession> GetByStartRange(DateTime startUtc, DateTime endUtc)
    {
        using var connection = _factory.Open();
        var sessions = ReadSessions(connection,
            SelectColumns + " WHERE StartTime >= $start AND StartTime < $end ORDER BY StartTime;",
            cmd =>
            {
                cmd.Parameters.AddWithValue("$start", DbConvert.DateText(startUtc));
                cmd.Parameters.AddWithValue("$end", DbConvert.DateText(endUtc));
            });
        foreach (var s in sessions)
            s.Orders = LoadOrders(connection, s.Id);
        return sessions;
    }

    public int AddOrder(OrderItem order)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO Orders (SessionId, MenuItemId, Name, UnitPrice, Quantity, CreatedAt)
VALUES ($sessionId, $menuItemId, $name, $unitPrice, $quantity, $createdAt);
SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$sessionId", order.SessionId);
        cmd.Parameters.AddWithValue("$menuItemId", (object?)order.MenuItemId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$name", order.Name);
        cmd.Parameters.AddWithValue("$unitPrice", DbConvert.Money(order.UnitPrice));
        cmd.Parameters.AddWithValue("$quantity", order.Quantity);
        cmd.Parameters.AddWithValue("$createdAt", DbConvert.DateText(order.CreatedAt));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void RemoveOrder(int orderId)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Orders WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", orderId);
        cmd.ExecuteNonQuery();
    }

    public List<OrderItem> GetOrders(int sessionId)
    {
        using var connection = _factory.Open();
        return LoadOrders(connection, sessionId);
    }

    // ---- helpers ----

    private const string SelectColumns = @"
SELECT Id, DeviceId, DeviceName, DeviceType, PlayMode, StartTime, EndTime,
       PlannedMinutes, HourlyRate, Status, TimeCharge, OrdersCharge, TotalCharge
FROM Sessions";

    private static void BindSession(SqliteCommand cmd, GameSession s)
    {
        cmd.Parameters.AddWithValue("$deviceId", s.DeviceId);
        cmd.Parameters.AddWithValue("$deviceName", s.DeviceName);
        cmd.Parameters.AddWithValue("$deviceType", (int)s.DeviceType);
        cmd.Parameters.AddWithValue("$playMode", (int)s.PlayMode);
        cmd.Parameters.AddWithValue("$startTime", DbConvert.DateText(s.StartTime));
        cmd.Parameters.AddWithValue("$endTime", s.EndTime is null ? DBNull.Value : DbConvert.DateText(s.EndTime.Value));
        cmd.Parameters.AddWithValue("$plannedMinutes", (object?)s.PlannedMinutes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$hourlyRate", DbConvert.Money(s.HourlyRate));
        cmd.Parameters.AddWithValue("$status", (int)s.Status);
        cmd.Parameters.AddWithValue("$timeCharge", DbConvert.Money(s.TimeCharge));
        cmd.Parameters.AddWithValue("$ordersCharge", DbConvert.Money(s.OrdersCharge));
        cmd.Parameters.AddWithValue("$totalCharge", DbConvert.Money(s.TotalCharge));
    }

    private static List<GameSession> ReadSessions(SqliteConnection connection, string sql, Action<SqliteCommand> bind)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        bind(cmd);
        var list = new List<GameSession>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    private static List<OrderItem> LoadOrders(SqliteConnection connection, int sessionId)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
SELECT Id, SessionId, MenuItemId, Name, UnitPrice, Quantity, CreatedAt
FROM Orders WHERE SessionId = $sessionId ORDER BY CreatedAt;";
        cmd.Parameters.AddWithValue("$sessionId", sessionId);

        var orders = new List<OrderItem>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(new OrderItem
            {
                Id = reader.GetInt32(0),
                SessionId = reader.GetInt32(1),
                MenuItemId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                Name = reader.GetString(3),
                UnitPrice = DbConvert.ToMoney(reader.GetString(4)),
                Quantity = reader.GetInt32(5),
                CreatedAt = DbConvert.ToDate(reader.GetString(6))
            });
        }
        return orders;
    }

    private static GameSession Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        DeviceId = r.GetInt32(1),
        DeviceName = r.GetString(2),
        DeviceType = (DeviceType)r.GetInt32(3),
        PlayMode = (PlayMode)r.GetInt32(4),
        StartTime = DbConvert.ToDate(r.GetString(5)),
        EndTime = r.IsDBNull(6) ? null : DbConvert.ToDate(r.GetString(6)),
        PlannedMinutes = r.IsDBNull(7) ? null : r.GetInt32(7),
        HourlyRate = DbConvert.ToMoney(r.GetString(8)),
        Status = (SessionStatus)r.GetInt32(9),
        TimeCharge = DbConvert.ToMoney(r.GetString(10)),
        OrdersCharge = DbConvert.ToMoney(r.GetString(11)),
        TotalCharge = DbConvert.ToMoney(r.GetString(12))
    };
}
