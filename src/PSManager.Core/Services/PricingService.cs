using PSManager.Core.Models;

namespace PSManager.Core.Services;

/// <summary>حساب تكلفة الوقت والطلبات.</summary>
public class PricingService
{
    /// <summary>
    /// حساب تكلفة الوقت = سعر الساعة × (عدد الدقايق ÷ 60)، مقرّبة لأقرب قرشين.
    /// </summary>
    public decimal CalculateTimeCharge(decimal hourlyRate, double minutes)
    {
        if (hourlyRate < 0) throw new ArgumentOutOfRangeException(nameof(hourlyRate));
        if (minutes < 0) minutes = 0;

        decimal hours = (decimal)minutes / 60m;
        decimal charge = hourlyRate * hours;
        return Math.Round(charge, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>إجمالي المشروبات/الطلبات.</summary>
    public decimal CalculateOrdersTotal(IEnumerable<OrderItem> orders) =>
        orders.Sum(o => o.LineTotal);

    /// <summary>
    /// عدد الدقايق المحتسبة على الجلسة:
    /// - بوقت محدّد: المدة المحجوزة.
    /// - أوبن: الفرق بين البداية والنهاية الفعلية.
    /// </summary>
    public double ResolveBillableMinutes(GameSession session, DateTime endTimeUtc)
    {
        if (session.PlannedMinutes is int planned)
            return planned;

        double elapsed = (endTimeUtc - session.StartTime).TotalMinutes;
        return elapsed < 0 ? 0 : elapsed;
    }
}
