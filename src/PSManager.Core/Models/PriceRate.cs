namespace PSManager.Core.Models;

/// <summary>
/// سعر الساعة لكل تركيبة (نوع جهاز + نوع لعب).
/// يوجد 4 تركيبات أساسية: PS4 فردي / PS4 ملتي / PS5 فردي / PS5 ملتي.
/// </summary>
public class PriceRate
{
    public int Id { get; set; }

    public DeviceType DeviceType { get; set; }

    public PlayMode PlayMode { get; set; }

    /// <summary>سعر الساعة بالجنيه.</summary>
    public decimal HourlyRate { get; set; }
}
