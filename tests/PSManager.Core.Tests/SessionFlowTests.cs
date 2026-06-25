using PSManager.Core;
using PSManager.Core.Models;
using Xunit;

namespace PSManager.Core.Tests;

/// <summary>اختبارات تكامل على قاعدة بيانات SQLite حقيقية (ملف مؤقت).</summary>
public class SessionFlowTests : IDisposable
{
    private readonly string _dbPath;
    private readonly AppServices _app;

    public SessionFlowTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"psmanager_test_{Guid.NewGuid():N}.db");
        _app = new AppServices(_dbPath);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }

    [Fact]
    public void DefaultOwner_IsSeeded_AndCanLogin()
    {
        Assert.NotNull(_app.Auth.Login("admin", "admin123"));
        Assert.Null(_app.Auth.Login("admin", "wrong"));
    }

    [Fact]
    public void DefaultRates_AreSeeded()
    {
        Assert.Equal(15m, _app.Rates.GetHourlyRate(DeviceType.PS4, PlayMode.Single));
        Assert.Equal(30m, _app.Rates.GetHourlyRate(DeviceType.PS5, PlayMode.Multi));
        Assert.Equal(4, _app.Rates.GetAll().Count);
    }

    [Fact]
    public void FixedTimeSession_CalculatesTotal_WithOrders()
    {
        int deviceId = _app.Devices.Create(new Device { Name = "جهاز 1", Type = DeviceType.PS5 });

        // PS5 ملتي = 30/ساعة، جلسة ساعتين = 60
        var session = _app.SessionService.StartSession(deviceId, PlayMode.Multi, plannedMinutes: 120);
        _app.SessionService.AddCustomOrder(session.Id, "كولا", unitPrice: 10, quantity: 2); // 20

        var finished = _app.SessionService.EndSession(session.Id);

        Assert.Equal(60m, finished.TimeCharge);
        Assert.Equal(20m, finished.OrdersCharge);
        Assert.Equal(80m, finished.TotalCharge);
        Assert.Equal(SessionStatus.Finished, finished.Status);
    }

    [Fact]
    public void OpenSession_ChargesByElapsedTime()
    {
        int deviceId = _app.Devices.Create(new Device { Name = "جهاز 2", Type = DeviceType.PS4 });

        // PS4 فردي = 15/ساعة، أوبن
        var session = _app.SessionService.StartSession(deviceId, PlayMode.Single, plannedMinutes: null);
        // إنهاء بعد ساعة من البداية المسجّلة.
        var finished = _app.SessionService.EndSession(session.Id, session.StartTime.AddHours(1));

        Assert.Equal(15m, finished.TimeCharge);
        Assert.Equal(15m, finished.TotalCharge);
    }

    [Fact]
    public void CannotStartTwoActiveSessions_OnSameDevice()
    {
        int deviceId = _app.Devices.Create(new Device { Name = "جهاز 3", Type = DeviceType.PS4 });
        _app.SessionService.StartSession(deviceId, PlayMode.Single, 60);

        Assert.Throws<InvalidOperationException>(
            () => _app.SessionService.StartSession(deviceId, PlayMode.Single, 60));
    }

    [Fact]
    public void DailySummary_AggregatesSessionsForToday()
    {
        int deviceId = _app.Devices.Create(new Device { Name = "جهاز 4", Type = DeviceType.PS5 });

        var s1 = _app.SessionService.StartSession(deviceId, PlayMode.Single, 60); // PS5 فردي = 25
        _app.SessionService.EndSession(s1.Id);

        var summary = _app.SessionService.GetDailySummary(DateTime.Now);

        Assert.Equal(1, summary.SessionsCount);
        Assert.Equal(25m, summary.TotalRevenue);
    }

    [Fact]
    public void RemoveOrder_UpdatesTotalOnEnd()
    {
        int deviceId = _app.Devices.Create(new Device { Name = "جهاز 5", Type = DeviceType.PS4 });
        var session = _app.SessionService.StartSession(deviceId, PlayMode.Single, 60); // 15
        var order = _app.SessionService.AddCustomOrder(session.Id, "عصير", 12, 1);

        _app.SessionService.RemoveOrder(order.Id);
        var finished = _app.SessionService.EndSession(session.Id);

        Assert.Equal(0m, finished.OrdersCharge);
        Assert.Equal(15m, finished.TotalCharge);
    }
}
