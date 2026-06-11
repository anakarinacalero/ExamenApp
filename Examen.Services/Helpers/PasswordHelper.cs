using System.Security.Cryptography;

namespace Examen.Services.Helpers;

internal static class PasswordHelper
{
    internal static string Hash(string pPassword)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(pPassword, salt, 350_000, HashAlgorithmName.SHA512, 64);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    internal static bool Verify(string pPassword, string pStoredHash)
    {
        var parts = pStoredHash.Split(':', 2);
        if (parts.Length != 2) return false;
        var salt     = Convert.FromBase64String(parts[0]);
        var hash     = Convert.FromBase64String(parts[1]);
        var testHash = Rfc2898DeriveBytes.Pbkdf2(pPassword, salt, 350_000, HashAlgorithmName.SHA512, 64);
        return CryptographicOperations.FixedTimeEquals(hash, testHash);
    }
}
