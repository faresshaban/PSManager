using PSManager.Core.Data;
using PSManager.Core.Services;

namespace PSManager.Core;

/// <summary>
/// نقطة تجميع الخدمات (Composition Root). بتجهّز قاعدة البيانات وكل الـ repositories/services.
/// تطبيق الـ WPF بيعمل instance واحد منها ويستخدمه في كل الشاشات.
/// </summary>
public class AppServices
{
    public SqliteConnectionFactory ConnectionFactory { get; }

    public UserRepository Users { get; }
    public DeviceRepository Devices { get; }
    public PriceRateRepository Rates { get; }
    public MenuItemRepository MenuItems { get; }
    public SessionRepository Sessions { get; }

    public AuthService Auth { get; }
    public PricingService Pricing { get; }
    public SessionService SessionService { get; }

    public AppServices(string databasePath)
    {
        ConnectionFactory = new SqliteConnectionFactory(databasePath);
        new DatabaseInitializer(ConnectionFactory).Initialize();

        Users = new UserRepository(ConnectionFactory);
        Devices = new DeviceRepository(ConnectionFactory);
        Rates = new PriceRateRepository(ConnectionFactory);
        MenuItems = new MenuItemRepository(ConnectionFactory);
        Sessions = new SessionRepository(ConnectionFactory);

        Auth = new AuthService(Users);
        Pricing = new PricingService();
        SessionService = new SessionService(Sessions, Devices, Rates, Pricing);
    }

    /// <summary>المسار الافتراضي لقاعدة البيانات في مجلد بيانات المستخدم.</summary>
    public static string DefaultDatabasePath()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PSManager");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "psmanager.db");
    }
}
