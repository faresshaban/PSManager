using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PSManager.Core.Models;

namespace PSManager.App.Views;

public partial class SettingsView : UserControl
{
    private static readonly Brush Danger = new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26));
    private static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x16, 0xA3, 0x4A));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));

    public SettingsView() => InitializeComponent();

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        bool isOwner = App.CurrentUser?.Role == UserRole.Owner;
        UsersCard.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        if (isOwner) RefreshUsers();
    }

    private void OnChangePasswordClick(object sender, RoutedEventArgs e)
    {
        PassStatus.Visibility = Visibility.Collapsed;

        if (App.CurrentUser is null) return;
        if (NewPass.Password != ConfirmPass.Password)
        {
            ShowPassStatus("كلمتا السر الجديدتان غير متطابقتين.", false);
            return;
        }

        try
        {
            App.Services.Auth.ChangePassword(App.CurrentUser.Id, CurrentPass.Password, NewPass.Password);
            CurrentPass.Clear();
            NewPass.Clear();
            ConfirmPass.Clear();
            ShowPassStatus("تم تغيير كلمة السر بنجاح ✓", true);
        }
        catch (Exception ex)
        {
            ShowPassStatus(ex.Message, false);
        }
    }

    private void OnAddUserClick(object sender, RoutedEventArgs e)
    {
        UserStatus.Visibility = Visibility.Collapsed;

        var role = RoleBox.SelectedIndex == 0 ? UserRole.Owner : UserRole.Staff;
        try
        {
            App.Services.Auth.CreateUser(NewUserName.Text, NewUserPass.Password, role);
            NewUserName.Clear();
            NewUserPass.Clear();
            ShowUserStatus("تم إضافة المستخدم ✓", true);
            RefreshUsers();
        }
        catch (Exception ex)
        {
            ShowUserStatus(ex.Message, false);
        }
    }

    private void RefreshUsers()
    {
        UsersList.Children.Clear();
        foreach (var user in App.Services.Users.GetAll())
        {
            string role = user.Role == UserRole.Owner ? "صاحب المحل" : "موظف";
            UsersList.Children.Add(new TextBlock
            {
                Text = $"• {user.Username} ({role})",
                Foreground = Muted,
                Margin = new Thickness(0, 2, 0, 2)
            });
        }
    }

    private void ShowPassStatus(string message, bool success)
    {
        PassStatus.Text = message;
        PassStatus.Foreground = success ? Accent : Danger;
        PassStatus.Visibility = Visibility.Visible;
    }

    private void ShowUserStatus(string message, bool success)
    {
        UserStatus.Text = message;
        UserStatus.Foreground = success ? Accent : Danger;
        UserStatus.Visibility = Visibility.Visible;
    }
}
