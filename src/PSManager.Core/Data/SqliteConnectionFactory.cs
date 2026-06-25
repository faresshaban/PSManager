using Microsoft.Data.Sqlite;

namespace PSManager.Core.Data;

/// <summary>
/// مسؤول عن فتح اتصالات SQLite. عزل طبقة الاتصال هنا بيخلي تحويل التطبيق
/// لاحقًا لسيرفر/قاعدة بيانات أونلاين أسهل (نغيّر الطبقة دي بس).
/// </summary>
public class SqliteConnectionFactory
{
    private readonly string _connectionString;

    public SqliteConnectionFactory(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
            throw new ArgumentException("مسار قاعدة البيانات مطلوب.", nameof(databasePath));

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // تفعيل المفاتيح الأجنبية لكل اتصال (مطفية افتراضيًا في SQLite).
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return connection;
    }
}
