using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using RemoteAccess.Contracts.Notification;

namespace RemoteAccess.Notification.Application.Email;

public sealed class EmailCodeService(EmailCodeOptions options, IEmailCodeStore store, IEmailSender sender)
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(options.Secret);

    public Task<bool> Reserve(IssueEmailCode message, CancellationToken ct)
    {
        var code = Code(message.OperationId, message.UserId, message.Email);
        return store.Reserve(message, Digest(message.UserId, message.Email, code), ct);
    }

    public Task<EmailCodeStatus> Verify(VerifyEmailCode message, CancellationToken ct) =>
        store.Verify(message, Digest(message.UserId, message.Email, message.Code), ct);

    public async Task Deliver(DeliverEmailCode message, CancellationToken ct)
    {
        if (!await store.NeedsDelivery(message, ct)) return;
        await sender.SendCode(message.Email, Code(message.OperationId, message.UserId, message.Email), ct);
        await store.MarkDelivered(message, ct);
    }

    // Redelivery of one issuance must produce the same code without storing plaintext in Redis or the delivery queue.
    private string Code(Guid operation, Guid user, string email)
    {
        var bytes = Mac($"issue:{operation:N}:{user:N}:{email}");
        return (BinaryPrimitives.ReadUInt64BigEndian(bytes) % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    private string Digest(Guid user, string email, string code) => Convert.ToHexString(Mac($"verify:{user:N}:{email}:{code}"));
    private byte[] Mac(string value) => HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(value));
}
