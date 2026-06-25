using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PSManager.App.Windows;
using PSManager.Core.Models;
using MenuItem = PSManager.Core.Models.MenuItem;

namespace PSManager.App.Views;

public partial class MenuView : UserControl
{
    private static readonly Brush Primary = new SolidColorBrush(Color.FromRgb(0x2D, 0x6C, 0xDF));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));
    private static readonly Brush Text = new SolidColorBrush(Color.FromRgb(0x11, 0x18, 0x27));
    private static readonly Brush Card = new SolidColorBrush(Colors.White);
    private static readonly Brush BorderColor = new SolidColorBrush(Color.FromRgb(0xE5, 0xE7, 0xEB));

    public MenuView() => InitializeComponent();

    private void OnLoaded(object sender, RoutedEventArgs e) => Refresh();

    public void Refresh()
    {
        ListPanel.Children.Clear();
        var items = App.Services.MenuItems.GetAll(activeOnly: false);

        if (items.Count == 0)
        {
            ListPanel.Children.Add(new TextBlock { Text = "مفيش أصناف لسه.", Foreground = Muted, Margin = new Thickness(8) });
            return;
        }

        foreach (var item in items)
            ListPanel.Children.Add(BuildRow(item));
    }

    private Border BuildRow(MenuItem item)
    {
        var dock = new DockPanel { LastChildFill = false };

        var info = new StackPanel { Orientation = Orientation.Horizontal };
        info.Children.Add(new TextBlock
        {
            Text = item.Name,
            FontWeight = FontWeights.Bold,
            FontSize = 15,
            Foreground = Text,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 10, 0)
        });
        info.Children.Add(new TextBlock
        {
            Text = $"{item.Price:0.##} ج",
            Foreground = Muted,
            VerticalAlignment = VerticalAlignment.Center
        });
        if (!item.IsActive)
            info.Children.Add(new TextBlock { Text = "(متوقف)", Foreground = Muted, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        DockPanel.SetDock(info, Dock.Right);
        dock.Children.Add(info);

        var actions = new StackPanel { Orientation = Orientation.Horizontal };
        var renameBtn = GhostButton("تعديل الاسم");
        renameBtn.Click += (_, _) => Rename(item);
        var priceBtn = GhostButton("تعديل السعر");
        priceBtn.Click += (_, _) => EditPrice(item);
        var toggleBtn = GhostButton(item.IsActive ? "إيقاف" : "تفعيل");
        toggleBtn.Click += (_, _) => Toggle(item);
        actions.Children.Add(renameBtn);
        actions.Children.Add(priceBtn);
        actions.Children.Add(toggleBtn);
        DockPanel.SetDock(actions, Dock.Left);
        dock.Children.Add(actions);

        return new Border
        {
            Background = Card,
            BorderBrush = BorderColor,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 10, 14, 10),
            Margin = new Thickness(8, 4, 8, 4),
            Child = dock
        };
    }

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("اكتب اسم الصنف.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!TryParsePrice(PriceBox.Text, out decimal price))
        {
            MessageBox.Show("اكتب سعر صحيح.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        App.Services.MenuItems.Create(new MenuItem { Name = name, Price = price, IsActive = true });
        NameBox.Clear();
        PriceBox.Clear();
        Refresh();
    }

    private void Rename(MenuItem item)
    {
        var dialog = new PromptDialog("الاسم الجديد:", item.Name) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            item.Name = dialog.Value;
            App.Services.MenuItems.Update(item);
            Refresh();
        }
    }

    private void EditPrice(MenuItem item)
    {
        var dialog = new PromptDialog("السعر الجديد:", item.Price.ToString("0.##", CultureInfo.CurrentCulture))
        {
            Owner = Window.GetWindow(this)
        };
        if (dialog.ShowDialog() == true)
        {
            if (!TryParsePrice(dialog.Value, out decimal price))
            {
                MessageBox.Show("سعر غير صحيح.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            item.Price = price;
            App.Services.MenuItems.Update(item);
            Refresh();
        }
    }

    private void Toggle(MenuItem item)
    {
        if (item.IsActive)
        {
            App.Services.MenuItems.Deactivate(item.Id);
        }
        else
        {
            item.IsActive = true;
            App.Services.MenuItems.Update(item);
        }
        Refresh();
    }

    private static bool TryParsePrice(string text, out decimal price) =>
        decimal.TryParse((text ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) && price >= 0;

    private static Button GhostButton(string text) => new()
    {
        Content = text,
        Background = Brushes.Transparent,
        Foreground = Primary,
        BorderThickness = new Thickness(0),
        Padding = new Thickness(10, 6, 10, 6),
        Margin = new Thickness(4),
        FontWeight = FontWeights.SemiBold,
        Cursor = System.Windows.Input.Cursors.Hand
    };
}
