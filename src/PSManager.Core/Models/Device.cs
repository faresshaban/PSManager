namespace PSManager.Core.Models;

/// <summary>جهاز بلايستيشن داخل المحل.</summary>
public class Device
{
    public int Id { get; set; }

    /// <summary>اسم أو رقم الجهاز (مثال: جهاز 1).</summary>
    public string Name { get; set; } = string.Empty;

    public DeviceType Type { get; set; }

    /// <summary>هل الجهاز متاح للاستخدام (مش متشال/معطل).</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
