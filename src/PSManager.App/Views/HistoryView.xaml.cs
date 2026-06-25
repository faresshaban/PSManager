using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using PSManager.Core.Models;
using PSManager.Core.Services;

namespace PSManager.App.Views;

public partial class HistoryView : UserControl
{
    public HistoryView() => InitializeComponent();

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        DayPicker.SelectedDate = DateTime.Today;
        Load(DateTime.Today);
    }

    private void OnLoadClick(object sender, RoutedEventArgs e)
    {
        var day = DayPicker.SelectedDate ?? DateTime.Today;
        Load(day);
    }

    private void Load(DateTime localDay)
    {
        DailySummary summary = App.Services.SessionService.GetDailySummary(localDay);

        var rows = summary.Sessions.Select(ToRow).ToList();
        Grid.ItemsSource = rows;

        CountText.Text = summary.SessionsCount.ToString(CultureInfo.CurrentCulture);
        TimeRevText.Text = $"{summary.TimeRevenue:0.##} ج";
        OrdersRevText.Text = $"{summary.OrdersRevenue:0.##} ج";
        TotalRevText.Text = $"{summary.TotalRevenue:0.##} ج";
    }

    private static HistoryRow ToRow(GameSession s)
    {
        DateTime startLocal = s.StartTime.ToLocalTime();
        string endText = s.EndTime is null ? "—" : s.EndTime.Value.ToLocalTime().ToString("HH:mm", CultureInfo.CurrentCulture);

        string durationText;
        if (s.EndTime is not null)
        {
            var dur = s.EndTime.Value - s.StartTime;
            durationText = $"{(int)dur.TotalMinutes} دقيقة";
        }
        else
        {
            durationText = s.IsOpenSession ? "أوبن" : $"{s.PlannedMinutes} دقيقة";
        }

        return new HistoryRow
        {
            DeviceName = s.DeviceName,
            TypeText = s.DeviceType == DeviceType.PS5 ? "PS5" : "PS4",
            ModeText = s.PlayMode == PlayMode.Multi ? "ملتي" : "فردي",
            StartText = startLocal.ToString("HH:mm", CultureInfo.CurrentCulture),
            EndText = endText,
            DurationText = durationText,
            OrdersText = s.Orders.Count == 0 ? "—" : string.Join("، ", s.Orders.Select(o => $"{o.Name}×{o.Quantity}")),
            TimeChargeText = $"{s.TimeCharge:0.##}",
            OrdersChargeText = $"{s.OrdersCharge:0.##}",
            TotalText = $"{s.TotalCharge:0.##}",
            StatusText = s.Status == SessionStatus.Finished ? "منتهية" : "شغالة"
        };
    }

    private sealed class HistoryRow
    {
        public string DeviceName { get; init; } = "";
        public string TypeText { get; init; } = "";
        public string ModeText { get; init; } = "";
        public string StartText { get; init; } = "";
        public string EndText { get; init; } = "";
        public string DurationText { get; init; } = "";
        public string OrdersText { get; init; } = "";
        public string TimeChargeText { get; init; } = "";
        public string OrdersChargeText { get; init; } = "";
        public string TotalText { get; init; } = "";
        public string StatusText { get; init; } = "";
    }
}
