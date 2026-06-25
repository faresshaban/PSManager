using System.IO;
using PSManager.Core;

namespace PSManager.App;

/// <summary>تسجيل بسيط للأخطاء في ملف داخل مجلد بيانات التطبيق.</summary>
public static class AppLogger
{
    private static readonly object Sync = new();

    public static string LogFilePath
    {
        get
        {
            string dir = Path.GetDirectoryName(AppServices.DefaultDatabasePath())!;
            string logsDir = Path.Combine(dir, "logs");
            Directory.CreateDirectory(logsDir);
            return Path.Combine(logsDir, "app.log");
        }
    }

    public static void Error(string context, Exception ex)
    {
        Write($"[ERROR] {context}\n{ex}");
    }

    public static void Info(string message)
    {
        Write($"[INFO] {message}");
    }

    private static void Write(string entry)
    {
        try
        {
            lock (Sync)
            {
                File.AppendAllText(LogFilePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {entry}{Environment.NewLine}");
            }
        }
        catch
        {
            // لا نوقف التطبيق لو فشل التسجيل نفسه.
        }
    }
}
