using System.Security.Cryptography;
using System.Text;

namespace CarRental.Web.Infrastructure.Security;

public static class SessionFingerprint
{
    public const string ClaimType = "carrental:session_version";

    public static string Create(string passwordHash)
    {
        var bytes = Encoding.UTF8.GetBytes(passwordHash);

        return Convert.ToHexString(
            SHA256.HashData(bytes));
    }

    public static bool Matches(
        string? fingerprint,
        string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(fingerprint))
            return false;

        var expected = Create(passwordHash);

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(fingerprint),
            Encoding.UTF8.GetBytes(expected));
    }
}
