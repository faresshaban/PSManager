using System.Windows;
using System.Windows.Input;

namespace PSManager.App.Windows;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => UsernameBox.Focus();
        PasswordBox.KeyDown += OnKeyDown;
        UsernameBox.KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            TryLogin();
    }

    private void OnLoginClick(object sender, RoutedEventArgs e) => TryLogin();

    private void TryLogin()
    {
        ErrorText.Visibility = Visibility.Collapsed;
        var user = App.Services.Auth.Login(UsernameBox.Text, PasswordBox.Password);
        if (user is null)
        {
            ErrorText.Text = "اسم المستخدم أو كلمة السر غير صحيحة.";
            ErrorText.Visibility = Visibility.Visible;
            return;
        }

        App.CurrentUser = user;
        DialogResult = true;
        Close();
    }
}
