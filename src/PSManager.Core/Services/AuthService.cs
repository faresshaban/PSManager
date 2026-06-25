using PSManager.Core.Data;
using PSManager.Core.Models;
using PSManager.Core.Security;

namespace PSManager.Core.Services;

/// <summary>تسجيل الدخول وإدارة المستخدمين بشكل آمن.</summary>
public class AuthService
{
    private readonly UserRepository _users;

    public AuthService(UserRepository users) => _users = users;

    /// <summary>محاولة تسجيل دخول. بترجّع المستخدم لو البيانات صح، وإلا null.</summary>
    public User? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        var user = _users.GetByUsername(username.Trim());
        if (user is null)
            return null;

        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public int CreateUser(string username, string password, UserRole role)
    {
        username = (username ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("اسم المستخدم مطلوب.", nameof(username));
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new ArgumentException("كلمة السر لازم تكون 6 حروف على الأقل.", nameof(password));
        if (_users.GetByUsername(username) is not null)
            throw new InvalidOperationException("اسم المستخدم موجود بالفعل.");

        var user = new User
        {
            Username = username,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role
        };
        return _users.Create(user);
    }

    public void ChangePassword(int userId, string currentPassword, string newPassword)
    {
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            throw new ArgumentException("كلمة السر الجديدة لازم تكون 6 حروف على الأقل.", nameof(newPassword));

        var user = _users.GetAll().FirstOrDefault(u => u.Id == userId)
                   ?? throw new InvalidOperationException("المستخدم غير موجود.");

        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash))
            throw new InvalidOperationException("كلمة السر الحالية غير صحيحة.");

        _users.UpdatePassword(userId, PasswordHasher.Hash(newPassword));
    }
}
