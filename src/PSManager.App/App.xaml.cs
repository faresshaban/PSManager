using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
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

        // نمنع الإغلاق التلقائي لما تتقفل نافذة الدخول قبل ظهور النافذة الرئيسية.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        RegisterGlobalExceptionHandlers();

        try
        {
            Services = new AppServices(AppServices.DefaultDatabasePath());
        }
        catch (Exception ex)
        {
            FailFast("حصلت مشكلة في تجهيز قاعدة البيانات", ex);
            return;
        }

        try
        {
            var login = new LoginWindow();
            if (login.ShowDialog() == true && CurrentUser is not null)
            {
                var main = new MainWindow();
                MainWindow = main;
                main.Show();
                // من دلوقتي التطبيق يقفل لما النافذة الرئيسية تتقفل.
                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            else
            {
                Shutdown();
            }
        }
        catch (Exception ex)
        {
            FailFast("حصلت مشكلة أثناء فتح التطبيق", ex);
        }
    }

    private void RegisterGlobalExceptionHandlers()
    {
        DispatcherUnhandledException += (_, args) =>
        {
            // نمنع انهيار التطبيق ونسجّل الخطأ، حتى لو فشل عرض الرسالة نفسه.
            args.Handled = true;
            AppLogger.Error("DispatcherUnhandledException", args.Exception);
            try
            {
                ShowError("حصل خطأ غير متوقع", args.Exception);
            }
            catch (Exception showEx)
            {
                AppLogger.Error("ShowError failed", showEx);
            }
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                AppLogger.Error("AppDomain.UnhandledException", ex);
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            AppLogger.Error("UnobservedTaskException", args.Exception);
            args.SetObserved();
        };
    }

    private void FailFast(string context, Exception ex)
    {
        AppLogger.Error(context, ex);
        ShowError(context, ex);
        Shutdown();
    }

    private static void ShowError(string context, Exception ex)
    {
        MessageBox.Show(
            $"{context}:\n{ex.Message}\n\nاتسجلت التفاصيل في:\n{AppLogger.LogFilePath}",
            "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
