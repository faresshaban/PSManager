using System.Globalization;

namespace PSManager.Core.Data;

/// <summary>
/// تحويلات موحّدة بين أنواع C# وتخزين SQLite.
/// الفلوس بتتخزن كنص (invariant) للحفاظ على الدقة، والتواريخ بصيغة ISO-8601 UTC.
/// </summary>
internal static class DbConvert
{
    public static string Money(decimal value) =>
        value.ToString(CultureInfo.InvariantCulture);

    public static decimal ToMoney(object value) =>
        decimal.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);

    public static string DateText(DateTime value) =>
        value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);

    public static DateTime ToDate(object value) =>
        DateTime.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!,
            CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}
