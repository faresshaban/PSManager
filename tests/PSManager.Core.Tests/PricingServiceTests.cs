using PSManager.Core.Models;
using PSManager.Core.Services;
using Xunit;

namespace PSManager.Core.Tests;

public class PricingServiceTests
{
    private readonly PricingService _pricing = new();

    [Theory]
    [InlineData(20, 60, 20)]    // ساعة كاملة
    [InlineData(20, 30, 10)]    // نص ساعة
    [InlineData(30, 120, 60)]   // ساعتين
    [InlineData(25, 90, 37.5)]  // ساعة ونص
    public void CalculateTimeCharge_Works(decimal rate, double minutes, decimal expected)
    {
        Assert.Equal(expected, _pricing.CalculateTimeCharge(rate, minutes));
    }

    [Fact]
    public void CalculateTimeCharge_TreatsNegativeMinutesAsZero()
    {
        Assert.Equal(0m, _pricing.CalculateTimeCharge(20, -10));
    }

    [Fact]
    public void CalculateOrdersTotal_SumsLineTotals()
    {
        var orders = new[]
        {
            new OrderItem { Name = "كولا", UnitPrice = 10, Quantity = 2 }, // 20
            new OrderItem { Name = "شيبسي", UnitPrice = 5, Quantity = 3 }, // 15
        };
        Assert.Equal(35m, _pricing.CalculateOrdersTotal(orders));
    }

    [Fact]
    public void ResolveBillableMinutes_UsesPlannedMinutes_WhenSet()
    {
        var session = new GameSession { PlannedMinutes = 60, StartTime = DateTime.UtcNow };
        // حتى لو عدّى وقت أطول، الجلسة المحجوزة بتتحاسب على المدة المحجوزة.
        double minutes = _pricing.ResolveBillableMinutes(session, session.StartTime.AddHours(3));
        Assert.Equal(60, minutes);
    }

    [Fact]
    public void ResolveBillableMinutes_UsesElapsed_ForOpenSession()
    {
        var start = DateTime.UtcNow;
        var session = new GameSession { PlannedMinutes = null, StartTime = start };
        double minutes = _pricing.ResolveBillableMinutes(session, start.AddMinutes(45));
        Assert.Equal(45, minutes, precision: 3);
    }
}
