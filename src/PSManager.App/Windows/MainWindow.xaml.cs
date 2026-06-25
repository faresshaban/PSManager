using System.Windows;
using System.Windows.Controls;

namespace PSManager.App.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        UserText.Text = App.CurrentUser is null
            ? string.Empty
            : $"أهلاً، {App.CurrentUser.Username}";

        // إعادة تحميل بيانات كل تبويب وقت ما يتفتح.
        SessionsTab.RefreshAll();
    }

    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        App.CurrentUser = null;
        var login = new LoginWindow();
        if (login.ShowDialog() == true && App.CurrentUser is not null)
        {
            var main = new MainWindow();
            Application.Current.MainWindow = main;
            main.Show();
            Close();
        }
        else
        {
            Application.Current.Shutdown();
        }
    }
}
