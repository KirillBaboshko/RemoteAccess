using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace RemoteAccess.Notification.Application.Email;

public sealed class EmailCodeGenerator(EmailCodeOptions options)
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(options.Secret);

    // Повторная доставка одной операции должна воспроизводить тот же код.
    public string Create(Guid operation, Guid user, string email)
    {
        var bytes = Mac($"issue:{operation:N}:{user:N}:{email}");
        return (BinaryPrimitives.ReadUInt64BigEndian(bytes) % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    public string Digest(Guid user, string email, string code) => Convert.ToHexString(Mac($"verify:{user:N}:{email}:{code}"));
    private byte[] Mac(string value) => HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(value));
}
