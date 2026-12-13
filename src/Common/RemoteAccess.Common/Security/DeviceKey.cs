using System.Security.Cryptography;

namespace RemoteAccess.Common.Security;

public static class DeviceKey
{
    // The agent generates and persists 32 random bytes before its first registration.
    public static bool IsValid(string? key) => key is { Length: 64 } && key.All(Uri.IsHexDigit);

    public static byte[] Hash(string key) => SHA256.HashData(Convert.FromHexString(key));

    public static bool Matches(string? key, byte[]? hash) => IsValid(key) && hash is not null
        && CryptographicOperations.FixedTimeEquals(Hash(key!), hash);
}
