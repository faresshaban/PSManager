using System.Security.Cryptography;

namespace PSManager.Core.Security;

/// <summary>
/// تشفير كلمات السر باستخدام PBKDF2 (SHA-256) مع salt عشوائي لكل مستخدم.
/// الصيغة المخزّنة: pbkdf2$sha256$&lt;iterations&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt;
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;      // 128-bit salt
    private const int KeySize = 32;       // 256-bit hash
    private const int Iterations = 100_000;
    private const char Delimiter = '$';
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public static string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("كلمة السر لا يمكن أن تكون فارغة.", nameof(password));

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);

        return string.Join(Delimiter,
            "pbkdf2",
            "sha256",
            Iterations.ToString(),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public static bool Verify(string password, string stored)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
            return false;

        string[] parts = stored.Split(Delimiter);
        if (parts.Length != 5 || parts[0] != "pbkdf2")
            return false;

        if (!int.TryParse(parts[2], out int iterations))
            return false;

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[3]);
            expected = Convert.FromBase64String(parts[4]);
        }
        catch (FormatException)
        {
            return false;
        }

        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);

        // مقارنة ثابتة الزمن لمنع timing attacks.
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
