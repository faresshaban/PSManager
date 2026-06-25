namespace PSManager.Core.Models;

/// <summary>جلسة لعب على جهاز.</summary>
public class GameSession
{
    public int Id { get; set; }

    public int DeviceId { get; set; }

    /// <summary>اسم الجهاز وقت الجلسة (للعرض في السجل).</summary>
    public string DeviceName { get; set; } = string.Empty;

    public DeviceType DeviceType { get; set; }

    public PlayMode PlayMode { get; set; }

    public DateTime StartTime { get; set; }

    /// <summary>وقت الإنهاء الفعلي (فاضي لو الجلسة لسه شغالة).</summary>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// المدة المحجوزة بالدقايق لو الجلسة بوقت محدّد (نص ساعة = 30).
    /// null معناها جلسة "أوبن" (مفتوحة) بتتحاسب على الوقت الفعلي.
    /// </summary>
    public int? PlannedMinutes { get; set; }

    /// <summary>سعر الساعة المطبّق على الجلسة (متخزّن وقت البدء).</summary>
    public decimal HourlyRate { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Active;

    /// <summary>قيمة حساب الوقت بعد الإنهاء.</summary>
    public decimal TimeCharge { get; set; }

    /// <summary>إجمالي المشروبات/الطلبات بعد الإنهاء.</summary>
    public decimal OrdersCharge { get; set; }

    /// <summary>الإجمالي النهائي (وقت + طلبات) بعد الإنهاء.</summary>
    public decimal TotalCharge { get; set; }

    public List<OrderItem> Orders { get; set; } = new();

    public bool IsOpenSession => PlannedMinutes is null;
}
