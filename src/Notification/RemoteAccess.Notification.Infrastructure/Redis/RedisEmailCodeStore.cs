using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Infrastructure.Redis;

public sealed class RedisEmailCodeStore(IRedisClient redis, EmailCodeOptions options) : IEmailCodeStore
{
    private static readonly string ReserveScript = Read("Reserve");
    private static readonly string VerifyScript = Read("Verify");
    private static readonly string BeginDeliveryScript = Read("BeginDelivery");

    public Task<bool> Reserve(IssueEmailCode message, string digest, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>(ReserveScript,
            [Key(message.UserId), Key(message.UserId) + ":cooldown", Key(message.UserId) + ":attempts",
                Key(message.UserId) + ":issue:" + message.OperationId], [],
            new { message.OperationId, digest, options.LifetimeSeconds, options.ResendSeconds, options.MaxAttempts }, ct);

    public async Task<bool> TryBeginDelivery(DeliverEmailCode message, Guid deliveryId, CancellationToken ct)
    {
        var result = await redis.ExecuteScriptAsync<int>(BeginDeliveryScript,
            [Key(message.UserId), Key(message.UserId) + ":delivery"], [],
            new { message.OperationId, deliveryId, leaseSeconds = options.DeliveryTimeoutSeconds + 30 }, ct);
        if (result == 2)
            throw new InvalidOperationException(ValidationErrorMessages.DeliveryInProgress);
        return result == 1;
    }

    public Task MarkDelivered(DeliverEmailCode message, Guid deliveryId, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>("""
            if redis.call('GET', KEYS[2]) == ARGV[2] then
                if redis.call('HGET', KEYS[1], 'operation') == ARGV[1] then redis.call('HSET', KEYS[1], 'sent', 1) end
                redis.call('DEL', KEYS[2])
            end
            return 'true'
            """, [Key(message.UserId), Key(message.UserId) + ":delivery"],
            [message.OperationId.ToString(), deliveryId.ToString()], new { }, ct);

    public Task ReleaseDelivery(DeliverEmailCode message, Guid deliveryId, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>("""
            if redis.call('GET', KEYS[1]) == ARGV[1] then redis.call('DEL', KEYS[1]) end
            return 'true'
            """, [Key(message.UserId) + ":delivery"], [deliveryId.ToString()], new { }, ct);

    public async Task<EmailCodeStatus> Verify(VerifyEmailCode message, string digest, CancellationToken ct)
    {
        var result = await redis.ExecuteScriptAsync<string>(VerifyScript, [Key(message.UserId), Key(message.UserId) + ":attempts"],
            [], new { message.OperationId, message.TicketId, digest, options.MaxAttempts, options.LifetimeSeconds }, ct);
        return result switch
        {
            "ok" => EmailCodeStatus.Verified,
            "invalid" => EmailCodeStatus.Invalid,
            "blocked" => EmailCodeStatus.RateLimited,
            _ => throw new InvalidDataException(ValidationErrorMessages.VerificationResultInvalid)
        };
    }

    private static string Key(Guid user) => $"email:{{{user:N}}}";
    private static string Read(string name)
    {
        var type = typeof(RedisEmailCodeStore);
        using var resource = type.Assembly.GetManifestResourceStream($"{type.Namespace}.Scripts.{name}.lua")
            ?? throw new InvalidOperationException(string.Format(ValidationErrorMessages.RedisScriptMissing, name));
        using var reader = new StreamReader(resource);
        return reader.ReadToEnd();
    }
}
