using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using RemoteAccess.Domain.Services.Passwords;

namespace RemoteAccess.Infrastructure.Services;

public sealed class PasswordHashProvider : IPasswordHashProvider
{
    private readonly PasswordHasher<object> _hasher = new();
    private static readonly object Context = new();

    public string Hash(string password) => _hasher.HashPassword(Context, password);

    public PasswordVerificationOutcome Verify(string password, string passwordHash, string? legacySalt)
    {
        if (string.IsNullOrEmpty(passwordHash)) return PasswordVerificationOutcome.Failed;
        if (!string.IsNullOrEmpty(legacySalt))
        {
            var candidate = SHA256.HashData(Encoding.UTF8.GetBytes(password + legacySalt));
            Span<byte> stored = stackalloc byte[32];
            return Convert.TryFromBase64String(passwordHash, stored, out var size) && size == stored.Length
                && CryptographicOperations.FixedTimeEquals(candidate, stored)
                ? PasswordVerificationOutcome.SuccessRehashNeeded : PasswordVerificationOutcome.Failed;
        }
        return _hasher.VerifyHashedPassword(Context, passwordHash, password) switch
        {
            PasswordVerificationResult.Success => PasswordVerificationOutcome.Success,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordVerificationOutcome.SuccessRehashNeeded,
            _ => PasswordVerificationOutcome.Failed
        };
    }
}
