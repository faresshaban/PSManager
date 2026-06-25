using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using PSManager.Core.Models;
using MenuItem = PSManager.Core.Models.MenuItem;

namespace PSManager.App.Windows;

public partial class AddOrderDialog : Window
{
    private readonly int _sessionId;
    private readonly List<MenuItem> _menu;
    private const string CustomTag = "__custom__";

    public AddOrderDialog(int sessionId)
    {
        InitializeComponent();
        _sessionId = sessionId;
        _menu = App.Services.MenuItems.GetAll(activeOnly: true);

        foreach (var item in _menu)
            ItemBox.Items.Add(new ComboBoxItem { Content = $"{item.Name} - {item.Price:0.##} ج", Tag = item.Id });
        ItemBox.Items.Add(new ComboBoxItem { Content = "صنف مخصص…", Tag = CustomTag });
        ItemBox.SelectedIndex = 0;
    }

    private void OnItemChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CustomPanel is null) return;
        CustomPanel.Visibility = IsCustom() ? Visibility.Visible : Visibility.Collapsed;
    }

    private bool IsCustom() =>
        (ItemBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() == CustomTag;

    private void OnConfirm(object sender, RoutedEventArgs e)
    {
        ErrorText.Visibility = Visibility.Collapsed;

        if (!int.TryParse(QuantityBox.Text.Trim(), out int qty) || qty <= 0)
        {
            ShowError("اكتب كمية صحيحة أكبر من صفر.");
            return;
        }

        try
        {
            if (IsCustom())
            {
                string name = CustomNameBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    ShowError("اكتب اسم الصنف.");
                    return;
                }
                if (!decimal.TryParse(CustomPriceBox.Text.Trim(), NumberStyles.Number,
                        CultureInfo.CurrentCulture, out decimal price) || price < 0)
                {
                    ShowError("اكتب سعر صحيح.");
                    return;
                }
                App.Services.SessionService.AddCustomOrder(_sessionId, name, price, qty);
            }
            else
            {
                int id = Convert.ToInt32((ItemBox.SelectedItem as ComboBoxItem)!.Tag);
                var item = _menu.First(m => m.Id == id);
                App.Services.SessionService.AddOrderFromMenu(_sessionId, item, qty);
            }

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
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
