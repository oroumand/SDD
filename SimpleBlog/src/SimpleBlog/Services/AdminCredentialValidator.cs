using System.Security.Cryptography;
using System.Text;

namespace SimpleBlog.Services;

public sealed class AdminCredentialValidator(IConfiguration configuration)
{
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Admin:Email"])
        && !string.IsNullOrWhiteSpace(configuration["Admin:Password"]);

    public bool Validate(string email, string password)
    {
        var expectedEmail = configuration["Admin:Email"];
        var expectedPassword = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(expectedEmail) || string.IsNullOrWhiteSpace(expectedPassword))
        {
            return false;
        }

        return FixedTimeEquals(email.Trim().ToLowerInvariant(), expectedEmail.Trim().ToLowerInvariant())
            && FixedTimeEquals(password, expectedPassword);
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftHash = SHA256.HashData(Encoding.UTF8.GetBytes(left));
        var rightHash = SHA256.HashData(Encoding.UTF8.GetBytes(right));
        return CryptographicOperations.FixedTimeEquals(leftHash, rightHash);
    }
}
