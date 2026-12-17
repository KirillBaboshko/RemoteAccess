using RemoteAccess.Common.Errors;
using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Common.Security;
using SecurityMessages = RemoteAccess.Common.Security.ValidationErrorMessages;

namespace RemoteAccess.Common.Redis;

public sealed class RedisRequestLimiter(IRedisClient redis) : IRequestLimiter
{
    private static readonly string AcquireScript = Read("AcquireRequestLimit");

    public async Task EnsureAllowedAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, TimeSpan.FromMilliseconds(1));
        try
        {
            if (!await redis.ExecuteScriptAsync<bool>(AcquireScript, ["request-limit:" + key], [],
                new { limit, window = (long)window.TotalMilliseconds }, cancellationToken))
                throw new ApplicationErrorException(ErrorKind.RateLimited, SecurityMessages.RequestRateLimited, "request_rate_limited");
        }
        catch (RedisClientException error)
        {
            throw new ApplicationErrorException(ErrorKind.Unavailable, SecurityMessages.RequestLimiterUnavailable,
                "request_limiter_unavailable", error);
        }
    }

    private static string Read(string name)
    {
        var type = typeof(RedisRequestLimiter);
        using var resource = type.Assembly.GetManifestResourceStream($"{type.Namespace}.Scripts.{name}.lua")
            ?? throw new InvalidOperationException(string.Format(ValidationErrorMessages.RedisScriptMissing, name));
        using var reader = new StreamReader(resource);
        return reader.ReadToEnd();
    }
}
