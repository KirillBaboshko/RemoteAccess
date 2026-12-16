using RemoteAccess.Common.Errors;
using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Common.Security;
using SecurityMessages = RemoteAccess.Common.Security.ValidationErrorMessages;

namespace RemoteAccess.Common.Redis;

public sealed class RedisRequestLimiter(IRedisClient redis) : IRequestLimiter
{
    private const string Acquire = """
        local input = cjson.decode(ARGV[1])
        local count = tonumber(redis.call('GET', KEYS[1]) or '0')
        if count >= input.limit then return 'false' end
        count = redis.call('INCR', KEYS[1])
        if count == 1 then redis.call('PEXPIRE', KEYS[1], input.window) end
        return 'true'
        """;

    public async Task EnsureAllowedAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, TimeSpan.FromMilliseconds(1));
        try
        {
            if (!await redis.ExecuteScriptAsync<bool>(Acquire, ["request-limit:" + key], [],
                new { limit, window = (long)window.TotalMilliseconds }, cancellationToken))
                throw new ApplicationErrorException(ErrorKind.RateLimited, SecurityMessages.RequestRateLimited, "request_rate_limited");
        }
        catch (RedisClientException error)
        {
            throw new ApplicationErrorException(ErrorKind.Unavailable, SecurityMessages.RequestLimiterUnavailable,
                "request_limiter_unavailable", error);
        }
    }
}
