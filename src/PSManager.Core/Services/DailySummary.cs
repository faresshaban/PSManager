using PSManager.Core.Models;

namespace PSManager.Core.Services;

/// <summary>ملخص شغل يوم معيّن (للسجل).</summary>
public class DailySummary
{
    public DateTime Day { get; init; }
    public IReadOnlyList<GameSession> Sessions { get; init; } = Array.Empty<GameSession>();

    public int SessionsCount => Sessions.Count;
    public decimal TimeRevenue => Sessions.Sum(s => s.TimeCharge);
    public decimal OrdersRevenue => Sessions.Sum(s => s.OrdersCharge);
    public decimal TotalRevenue => Sessions.Sum(s => s.TotalCharge);
}
