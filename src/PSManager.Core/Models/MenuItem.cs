namespace PSManager.Core.Models;

/// <summary>صنف من المشروبات/الطلبات المتاحة في المنيو.</summary>
public class MenuItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>سعر الوحدة بالجنيه.</summary>
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
