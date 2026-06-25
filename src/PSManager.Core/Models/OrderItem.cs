namespace PSManager.Core.Models;

/// <summary>طلب (مشروب/صنف) متسجّل على جلسة معيّنة.</summary>
public class OrderItem
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    public int? MenuItemId { get; set; }

    /// <summary>اسم الصنف وقت الطلب (متخزّن عشان يفضل ثابت حتى لو اتغير المنيو).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>سعر الوحدة وقت الطلب.</summary>
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>إجمالي سعر السطر.</summary>
    public decimal LineTotal => UnitPrice * Quantity;
}
