using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using PSManager.App.Windows;
using PSManager.Core.Models;

namespace PSManager.App.Views;

public partial class SessionsView : UserControl
{
    private readonly DispatcherTimer _timer;
    private readonly List<Action> _liveUpdaters = new();

    private static readonly Brush Primary = new SolidColorBrush(Color.FromRgb(0x2D, 0x6C, 0xDF));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));
    private static readonly Brush Text = new SolidColorBrush(Color.FromRgb(0x11, 0x18, 0x27));
    private static readonly Brush Green = new SolidColorBrush(Color.FromRgb(0x16, 0xA3, 0x4A));
    private static readonly Brush Card = new SolidColorBrush(Colors.White);
    private static readonly Brush BorderColor = new SolidColorBrush(Color.FromRgb(0xE5, 0xE7, 0xEB));

    public SessionsView()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => { foreach (var u in _liveUpdaters) u(); };
        Loaded += (_, _) => { RefreshAll(); _timer.Start(); };
        Unloaded += (_, _) => _timer.Stop();
    }

    public void RefreshAll()
    {
        _liveUpdaters.Clear();
        CardsPanel.Children.Clear();

        var devices = App.Services.Devices.GetAll(activeOnly: true);
        int busy = 0;

        foreach (var device in devices)
        {
            var session = App.Services.SessionService.GetActiveByDevice(device.Id);
            if (session is not null) busy++;
            CardsPanel.Children.Add(BuildCard(device, session));
        }

        if (devices.Count == 0)
        {
            CardsPanel.Children.Add(new TextBlock
            {
                Text = "مفيش أجهزة. ضيف أجهزة من تبويب \"الأجهزة\".",
                Foreground = Muted,
                Margin = new Thickness(12)
            });
        }

        SummaryText.Text = $"الأجهزة: {devices.Count} • مشغولة: {busy} • متاحة: {devices.Count - busy}";
    }

    private Border BuildCard(Device device, GameSession? session)
    {
        var stack = new StackPanel();

        // الهيدر
        var header = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 0, 0, 8) };
        var title = new TextBlock
        {
            Text = device.Name,
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            Foreground = Text
        };
        DockPanel.SetDock(title, Dock.Right);
        header.Children.Add(title);
        header.Children.Add(Badge(device.Type == DeviceType.PS5 ? "PS5" : "PS4"));
        stack.Children.Add(header);

        if (session is null)
        {
            stack.Children.Add(new TextBlock { Text = "متاح", Foreground = Green, FontWeight = FontWeights.SemiBold });
            var startBtn = PrimaryButton("بدء جلسة");
            startBtn.Click += (_, _) => StartSession(device);
            stack.Children.Add(startBtn);
        }
        else
        {
            BuildActiveSession(stack, session);
        }

        return new Border
        {
            Background = Card,
            BorderBrush = BorderColor,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(16),
            Margin = new Thickness(8),
            Width = 300,
            Child = stack
        };
    }

    private void BuildActiveSession(StackPanel stack, GameSession session)
    {
        stack.Children.Add(new TextBlock
        {
            Text = session.PlayMode == PlayMode.Multi ? "ملتي" : "فردي",
            Foreground = Muted
        });

        string durationLabel = session.IsOpenSession
            ? "أوبن (مفتوح)"
            : $"محجوزة: {session.PlannedMinutes} دقيقة";
        stack.Children.Add(new TextBlock { Text = durationLabel, Foreground = Muted });

        stack.Children.Add(new TextBlock
        {
            Text = $"سعر الساعة: {session.HourlyRate:0.##} ج",
            Foreground = Muted
        });

        var elapsedText = new TextBlock { FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Primary, Margin = new Thickness(0, 6, 0, 0) };
        var totalText = new TextBlock { FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Text };
        stack.Children.Add(elapsedText);
        stack.Children.Add(totalText);

        decimal ordersTotal = session.Orders.Sum(o => o.LineTotal);
        if (session.Orders.Count > 0)
        {
            stack.Children.Add(new TextBlock
            {
                Text = $"طلبات: {session.Orders.Count} • {ordersTotal:0.##} ج",
                Foreground = Muted
            });
        }

        void Update()
        {
            var elapsed = DateTime.UtcNow - session.StartTime;
            if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
            elapsedText.Text = $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";

            double minutes = App.Services.Pricing.ResolveBillableMinutes(session, DateTime.UtcNow);
            decimal timeCharge = App.Services.Pricing.CalculateTimeCharge(session.HourlyRate, minutes);
            decimal total = timeCharge + ordersTotal;
            totalText.Text = $"الإجمالي التقديري: {total:0.##} ج";
        }
        Update();
        _liveUpdaters.Add(Update);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
        var orderBtn = PrimaryButton("إضافة طلب");
        orderBtn.Click += (_, _) => AddOrder(session.Id);
        var endBtn = DangerButton("إنهاء");
        endBtn.Click += (_, _) => EndSession(session.Id);
        buttons.Children.Add(orderBtn);
        buttons.Children.Add(endBtn);
        stack.Children.Add(buttons);
    }

    private void StartSession(Device device)
    {
        var dialog = new StartSessionDialog(device) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                App.Services.SessionService.StartSession(device.Id, dialog.SelectedPlayMode, dialog.PlannedMinutes);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    private void AddOrder(int sessionId)
    {
        var dialog = new AddOrderDialog(sessionId) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            RefreshAll();
    }

    private void EndSession(int sessionId)
    {
        try
        {
            var s = App.Services.SessionService.EndSession(sessionId);
            MessageBox.Show(
                $"تم إنهاء الجلسة على {s.DeviceName}\n\n" +
                $"حساب الوقت: {s.TimeCharge:0.##} ج\n" +
                $"المشروبات/الطلبات: {s.OrdersCharge:0.##} ج\n" +
                $"الإجمالي: {s.TotalCharge:0.##} ج",
                "تم الإنهاء", MessageBoxButton.OK, MessageBoxImage.Information);
            RefreshAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OnRefreshClick(object sender, RoutedEventArgs e) => RefreshAll();

    // ---- UI helpers ----

    private static Border Badge(string text) => new()
    {
        Background = Primary,
        CornerRadius = new CornerRadius(6),
        Padding = new Thickness(8, 2, 8, 2),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock { Text = text, Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 12 }
    };

    private static Button PrimaryButton(string text) => new()
    {
        Content = text,
        Background = Primary,
        Foreground = Brushes.White,
        BorderThickness = new Thickness(0),
        Padding = new Thickness(12, 6, 12, 6),
        Margin = new Thickness(4),
        FontWeight = FontWeights.SemiBold,
        Cursor = System.Windows.Input.Cursors.Hand
    };

    private static Button DangerButton(string text)
    {
        var b = PrimaryButton(text);
        b.Background = new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26));
        return b;
    }
}
