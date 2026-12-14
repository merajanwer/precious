using System.Security.Cryptography;
using System.Text;

namespace Precious.Application.Services;

public interface IPasswordService
{
    string HashPassword(string plainPassword);
    bool VerifyPassword(string plainPassword, string? passwordHash, string? legacyPlaintext, out bool needsRehash);
}

public sealed class PasswordService : IPasswordService
{
    public string HashPassword(string plainPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainPassword);
        return BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 11);
    }

    public bool VerifyPassword(string plainPassword, string? passwordHash, string? legacyPlaintext, out bool needsRehash)
    {
        needsRehash = false;
        if (string.IsNullOrEmpty(plainPassword))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(passwordHash))
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, passwordHash);
        }

        if (!string.IsNullOrEmpty(legacyPlaintext))
        {
            var left = Encoding.UTF8.GetBytes(plainPassword);
            var right = Encoding.UTF8.GetBytes(legacyPlaintext);
            if (left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right))
            {
                needsRehash = true;
                return true;
            }
        }

        return false;
    }
}
