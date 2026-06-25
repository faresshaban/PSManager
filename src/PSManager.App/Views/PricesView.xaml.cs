using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using PSManager.Core.Models;

namespace PSManager.App.Views;

public partial class PricesView : UserControl
{
    public PricesView() => InitializeComponent();

    private void OnLoaded(object sender, RoutedEventArgs e) => Refresh();

    public void Refresh()
    {
        var rates = App.Services.Rates;
        Ps4Single.Text = Fmt(rates.GetHourlyRate(DeviceType.PS4, PlayMode.Single));
        Ps4Multi.Text = Fmt(rates.GetHourlyRate(DeviceType.PS4, PlayMode.Multi));
        Ps5Single.Text = Fmt(rates.GetHourlyRate(DeviceType.PS5, PlayMode.Single));
        Ps5Multi.Text = Fmt(rates.GetHourlyRate(DeviceType.PS5, PlayMode.Multi));
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        StatusText.Visibility = Visibility.Collapsed;

        if (!TryParse(Ps4Single.Text, out var ps4s) ||
            !TryParse(Ps4Multi.Text, out var ps4m) ||
            !TryParse(Ps5Single.Text, out var ps5s) ||
            !TryParse(Ps5Multi.Text, out var ps5m))
        {
            MessageBox.Show("كل الأسعار لازم تكون أرقام صحيحة (صفر أو أكتر).",
                "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var rates = App.Services.Rates;
        rates.Upsert(DeviceType.PS4, PlayMode.Single, ps4s);
        rates.Upsert(DeviceType.PS4, PlayMode.Multi, ps4m);
        rates.Upsert(DeviceType.PS5, PlayMode.Single, ps5s);
        rates.Upsert(DeviceType.PS5, PlayMode.Multi, ps5m);

        StatusText.Text = "تم حفظ الأسعار ✓";
        StatusText.Visibility = Visibility.Visible;
    }

    private static string Fmt(decimal value) => value.ToString("0.##", CultureInfo.CurrentCulture);

    private static bool TryParse(string text, out decimal value) =>
        decimal.TryParse((text ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out value) && value >= 0;
}
