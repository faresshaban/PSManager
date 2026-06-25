using System.Windows;
using PSManager.App.Windows;
using PSManager.Core;
using PSManager.Core.Models;

namespace PSManager.App;

public partial class App : Application
{
    /// <summary>خدمات التطبيق المشتركة (قاعدة البيانات + الخدمات).</summary>
    public static AppServices Services { get; private set; } = null!;

    /// <summary>المستخدم اللي عامل تسجيل دخول حاليًا.</summary>
    public static User? CurrentUser { get; set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            Services = new AppServices(AppServices.DefaultDatabasePath());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "حصلت مشكلة في تجهيز قاعدة البيانات:\n" + ex.Message,
                "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        var login = new LoginWindow();
        if (login.ShowDialog() == true && CurrentUser is not null)
        {
            var main = new MainWindow();
            MainWindow = main;
            main.Show();
        }
        else
        {
            Shutdown();
        }
    }
}
