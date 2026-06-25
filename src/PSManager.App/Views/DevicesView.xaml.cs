using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PSManager.App.Windows;
using PSManager.Core.Models;

namespace PSManager.App.Views;

public partial class DevicesView : UserControl
{
    private static readonly Brush Primary = new SolidColorBrush(Color.FromRgb(0x2D, 0x6C, 0xDF));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));
    private static readonly Brush Text = new SolidColorBrush(Color.FromRgb(0x11, 0x18, 0x27));
    private static readonly Brush Card = new SolidColorBrush(Colors.White);
    private static readonly Brush BorderColor = new SolidColorBrush(Color.FromRgb(0xE5, 0xE7, 0xEB));

    public DevicesView() => InitializeComponent();

    private void OnLoaded(object sender, RoutedEventArgs e) => Refresh();

    public void Refresh()
    {
        ListPanel.Children.Clear();
        var devices = App.Services.Devices.GetAll(activeOnly: false);

        if (devices.Count == 0)
        {
            ListPanel.Children.Add(new TextBlock { Text = "مفيش أجهزة لسه.", Foreground = Muted, Margin = new Thickness(8) });
            return;
        }

        foreach (var device in devices)
            ListPanel.Children.Add(BuildRow(device));
    }

    private Border BuildRow(Device device)
    {
        var grid = new DockPanel { LastChildFill = false };

        var info = new StackPanel { Orientation = Orientation.Horizontal };
        info.Children.Add(new TextBlock
        {
            Text = device.Name,
            FontWeight = FontWeights.Bold,
            FontSize = 15,
            Foreground = Text,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 10, 0)
        });
        info.Children.Add(Badge(device.Type == DeviceType.PS5 ? "PS5" : "PS4"));
        info.Children.Add(new TextBlock
        {
            Text = device.IsActive ? "متاح" : "متعطل",
            Foreground = Muted,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 0, 0)
        });
        DockPanel.SetDock(info, Dock.Right);
        grid.Children.Add(info);

        var actions = new StackPanel { Orientation = Orientation.Horizontal };
        var renameBtn = GhostButton("تعديل الاسم");
        renameBtn.Click += (_, _) => Rename(device);
        actions.Children.Add(renameBtn);

        var toggleBtn = GhostButton(device.IsActive ? "تعطيل" : "تفعيل");
        toggleBtn.Click += (_, _) => Toggle(device);
        actions.Children.Add(toggleBtn);
        DockPanel.SetDock(actions, Dock.Left);
        grid.Children.Add(actions);

        return new Border
        {
            Background = Card,
            BorderBrush = BorderColor,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 10, 14, 10),
            Margin = new Thickness(8, 4, 8, 4),
            Child = grid
        };
    }

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("اكتب اسم الجهاز.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var type = TypeBox.SelectedIndex == 1 ? DeviceType.PS5 : DeviceType.PS4;
        App.Services.Devices.Create(new Device { Name = name, Type = type, IsActive = true });
        NameBox.Clear();
        Refresh();
    }

    private void Rename(Device device)
    {
        var dialog = new PromptDialog("الاسم الجديد للجهاز:", device.Name) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            device.Name = dialog.Value;
            App.Services.Devices.Update(device);
            Refresh();
        }
    }

    private void Toggle(Device device)
    {
        if (device.IsActive)
        {
            if (App.Services.SessionService.GetActiveByDevice(device.Id) is not null)
            {
                MessageBox.Show("الجهاز عليه جلسة شغالة، أنهِها الأول.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            App.Services.Devices.Deactivate(device.Id);
        }
        else
        {
            device.IsActive = true;
            App.Services.Devices.Update(device);
        }
        Refresh();
    }

    private static Border Badge(string text) => new()
    {
        Background = Primary,
        CornerRadius = new CornerRadius(6),
        Padding = new Thickness(8, 2, 8, 2),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock { Text = text, Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 12 }
    };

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
