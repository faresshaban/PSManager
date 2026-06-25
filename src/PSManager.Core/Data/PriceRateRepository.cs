using Microsoft.Data.Sqlite;
using PSManager.Core.Models;

namespace PSManager.Core.Data;

public class PriceRateRepository
{
    private readonly SqliteConnectionFactory _factory;

    public PriceRateRepository(SqliteConnectionFactory factory) => _factory = factory;

    public List<PriceRate> GetAll()
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, DeviceType, PlayMode, HourlyRate FROM PriceRates ORDER BY DeviceType, PlayMode;";

        var rates = new List<PriceRate>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            rates.Add(Map(reader));
        return rates;
    }

    public decimal GetHourlyRate(DeviceType type, PlayMode mode)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT HourlyRate FROM PriceRates WHERE DeviceType = $type AND PlayMode = $mode LIMIT 1;";
        cmd.Parameters.AddWithValue("$type", (int)type);
        cmd.Parameters.AddWithValue("$mode", (int)mode);
        var result = cmd.ExecuteScalar();
        return result is null ? 0m : DbConvert.ToMoney(result);
    }

    public void Upsert(DeviceType type, PlayMode mode, decimal hourlyRate)
    {
        using var connection = _factory.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
INSERT INTO PriceRates (DeviceType, PlayMode, HourlyRate)
VALUES ($type, $mode, $rate)
ON CONFLICT(DeviceType, PlayMode) DO UPDATE SET HourlyRate = excluded.HourlyRate;";
        cmd.Parameters.AddWithValue("$type", (int)type);
        cmd.Parameters.AddWithValue("$mode", (int)mode);
        cmd.Parameters.AddWithValue("$rate", DbConvert.Money(hourlyRate));
        cmd.ExecuteNonQuery();
    }

    private static PriceRate Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        DeviceType = (DeviceType)r.GetInt32(1),
        PlayMode = (PlayMode)r.GetInt32(2),
        HourlyRate = DbConvert.ToMoney(r.GetString(3))
    };
}
