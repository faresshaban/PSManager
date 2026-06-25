using System.Windows;
using System.Windows.Controls;
using PSManager.Core.Models;

namespace PSManager.App.Windows;

public partial class StartSessionDialog : Window
{
    private readonly Device _device;

    public PlayMode SelectedPlayMode { get; private set; }

    /// <summary>عدد الدقايق المحجوزة، أو null لجلسة أوبن.</summary>
    public int? PlannedMinutes { get; private set; }

    public StartSessionDialog(Device device)
    {
        InitializeComponent();
        _device = device;
        DeviceText.Text = $"بدء جلسة على {device.Name}";
        PlayModeBox.SelectionChanged += (_, _) => UpdateRate();
        UpdateRate();
    }

    private void OnDurationChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CustomPanel is null) return;
        CustomPanel.Visibility = SelectedTag() == "custom" ? Visibility.Visible : Visibility.Collapsed;
    }

    private string SelectedTag() =>
        (DurationBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "60";

    private PlayMode CurrentMode() =>
        PlayModeBox.SelectedIndex == 1 ? PlayMode.Multi : PlayMode.Single;

    private void UpdateRate()
    {
        if (RateText is null) return;
        decimal rate = App.Services.Rates.GetHourlyRate(_device.Type, CurrentMode());
        RateText.Text = $"سعر الساعة: {rate:0.##} جنيه";
    }

    private void OnConfirm(object sender, RoutedEventArgs e)
    {
        ErrorText.Visibility = Visibility.Collapsed;
        SelectedPlayMode = CurrentMode();

        string tag = SelectedTag();
        if (tag == "open")
        {
            PlannedMinutes = null;
        }
        else if (tag == "custom")
        {
            if (!int.TryParse(CustomMinutesBox.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowError("اكتب عدد دقايق صحيح أكبر من صفر.");
                return;
            }
            PlannedMinutes = minutes;
        }
        else
        {
            PlannedMinutes = int.Parse(tag);
        }

        DialogResult = true;
        Close();
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
