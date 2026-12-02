using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Infrastructure.Redis;

public sealed class RedisEmailCodeStore(IRedisClient redis, EmailCodeOptions options) : IEmailCodeStore
{
    private static readonly string ReserveScript = Read("Reserve");
    private static readonly string VerifyScript = Read("Verify");

    public Task<bool> Reserve(IssueEmailCode message, string digest, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>(ReserveScript,
            [Key(message.UserId), Key(message.UserId) + ":cooldown", Key(message.UserId) + ":attempts",
                Key(message.UserId) + ":issue:" + message.OperationId], [],
            new { message.OperationId, digest, options.LifetimeSeconds, options.ResendSeconds, options.MaxAttempts }, ct);

    public Task<bool> NeedsDelivery(DeliverEmailCode message, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>("""
            local current = redis.call('HGET', KEYS[1], 'operation')
            return cjson.encode(current == ARGV[1] and redis.call('HEXISTS', KEYS[1], 'sent') == 0
                and redis.call('HEXISTS', KEYS[1], 'verified') == 0)
            """, [Key(message.UserId)], [message.OperationId.ToString()], new { }, ct);

    public Task MarkDelivered(DeliverEmailCode message, CancellationToken ct) =>
        redis.ExecuteScriptAsync<bool>("""
            if redis.call('HGET', KEYS[1], 'operation') == ARGV[1] then redis.call('HSET', KEYS[1], 'sent', 1) end
            return 'true'
            """, [Key(message.UserId)], [message.OperationId.ToString()], new { }, ct);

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
