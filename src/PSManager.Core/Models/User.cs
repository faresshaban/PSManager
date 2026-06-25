namespace PSManager.Core.Models;

/// <summary>مستخدم التطبيق (صاحب المحل أو موظف).</summary>
public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    /// <summary>هاش كلمة السر (PBKDF2). مش بيتخزن الباسورد نفسه أبدًا.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Staff;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
