using PSManager.Core.Data;
using PSManager.Core.Models;

namespace PSManager.Core.Services;

/// <summary>منطق الجلسات: بدء/إنهاء، الطلبات، والسجل.</summary>
public class SessionService
{
    private readonly SessionRepository _sessions;
    private readonly DeviceRepository _devices;
    private readonly PriceRateRepository _rates;
    private readonly PricingService _pricing;

    public SessionService(
        SessionRepository sessions,
        DeviceRepository devices,
        PriceRateRepository rates,
        PricingService pricing)
    {
        _sessions = sessions;
        _devices = devices;
        _rates = rates;
        _pricing = pricing;
    }

    /// <summary>
    /// بدء جلسة جديدة على جهاز.
    /// <paramref name="plannedMinutes"/> = null معناها جلسة "أوبن" مفتوحة.
    /// </summary>
    public GameSession StartSession(int deviceId, PlayMode playMode, int? plannedMinutes)
    {
        var device = _devices.GetById(deviceId)
                     ?? throw new InvalidOperationException("الجهاز غير موجود.");
        if (!device.IsActive)
            throw new InvalidOperationException("الجهاز غير متاح.");
        if (_sessions.GetActiveByDevice(deviceId) is not null)
            throw new InvalidOperationException("الجهاز عليه جلسة شغالة بالفعل.");
        if (plannedMinutes is int m && m <= 0)
            throw new ArgumentException("المدة لازم تكون أكبر من صفر.", nameof(plannedMinutes));

        var session = new GameSession
        {
            DeviceId = device.Id,
            DeviceName = device.Name,
            DeviceType = device.Type,
            PlayMode = playMode,
            StartTime = DateTime.UtcNow,
            PlannedMinutes = plannedMinutes,
            HourlyRate = _rates.GetHourlyRate(device.Type, playMode),
            Status = SessionStatus.Active
        };
        session.Id = _sessions.Create(session);
        return session;
    }

    public OrderItem AddOrderFromMenu(int sessionId, MenuItem menuItem, int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("الكمية لازم تكون أكبر من صفر.", nameof(quantity));
        EnsureActive(sessionId);

        var order = new OrderItem
        {
            SessionId = sessionId,
            MenuItemId = menuItem.Id,
            Name = menuItem.Name,
            UnitPrice = menuItem.Price,
            Quantity = quantity,
            CreatedAt = DateTime.UtcNow
        };
        order.Id = _sessions.AddOrder(order);
        return order;
    }

    public OrderItem AddCustomOrder(int sessionId, string name, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("اسم الصنف مطلوب.", nameof(name));
        if (unitPrice < 0) throw new ArgumentException("السعر غير صحيح.", nameof(unitPrice));
        if (quantity <= 0) throw new ArgumentException("الكمية لازم تكون أكبر من صفر.", nameof(quantity));
        EnsureActive(sessionId);

        var order = new OrderItem
        {
            SessionId = sessionId,
            MenuItemId = null,
            Name = name.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity,
            CreatedAt = DateTime.UtcNow
        };
        order.Id = _sessions.AddOrder(order);
        return order;
    }

    public void RemoveOrder(int orderId) => _sessions.RemoveOrder(orderId);

    /// <summary>إنهاء الجلسة وحساب الإجمالي (وقت + طلبات).</summary>
    public GameSession EndSession(int sessionId, DateTime? endTimeUtc = null)
    {
        var session = _sessions.GetById(sessionId)
                      ?? throw new InvalidOperationException("الجلسة غير موجودة.");
        if (session.Status == SessionStatus.Finished)
            return session;

        DateTime end = endTimeUtc ?? DateTime.UtcNow;
        if (end < session.StartTime) end = session.StartTime;

        double minutes = _pricing.ResolveBillableMinutes(session, end);
        session.EndTime = end;
        session.TimeCharge = _pricing.CalculateTimeCharge(session.HourlyRate, minutes);
        session.OrdersCharge = _pricing.CalculateOrdersTotal(session.Orders);
        session.TotalCharge = session.TimeCharge + session.OrdersCharge;
        session.Status = SessionStatus.Finished;

        _sessions.Update(session);
        return session;
    }

    public List<GameSession> GetActiveSessions() => _sessions.GetActive();

    public GameSession? GetActiveByDevice(int deviceId) => _sessions.GetActiveByDevice(deviceId);

    public GameSession? GetSession(int sessionId) => _sessions.GetById(sessionId);

    /// <summary>الجلسات اللي بدأت في يوم محلي معيّن (للسجل).</summary>
    public List<GameSession> GetSessionsForLocalDay(DateTime localDay)
    {
        var startLocal = DateTime.SpecifyKind(localDay.Date, DateTimeKind.Local);
        var startUtc = startLocal.ToUniversalTime();
        var endUtc = startLocal.AddDays(1).ToUniversalTime();
        return _sessions.GetByStartRange(startUtc, endUtc);
    }

    public DailySummary GetDailySummary(DateTime localDay) => new()
    {
        Day = localDay.Date,
        Sessions = GetSessionsForLocalDay(localDay)
    };

    private void EnsureActive(int sessionId)
    {
        var session = _sessions.GetById(sessionId)
                      ?? throw new InvalidOperationException("الجلسة غير موجودة.");
        if (session.Status != SessionStatus.Active)
            throw new InvalidOperationException("الجلسة منتهية، لا يمكن إضافة طلبات.");
    }
}
