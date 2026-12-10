using Microsoft.Extensions.Options;
using RemoteAccess.Common.Redis;
using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using RemoteAccess.Signaling.Infrastructure.Database.Models;
using RemoteAccess.Signaling.Infrastructure.Redis.Models;

namespace RemoteAccess.Signaling.Infrastructure.Redis;

public sealed class RedisSessionStream
{
    private readonly IRedisClient _redis;
    private readonly SessionOptions _options;

    public RedisSessionStream(IRedisClient redis, IOptions<RedisClientSettings> redisOptions, IOptions<SessionOptions> options)
    {
        _redis = redis;
        _options = options.Value;
        StreamKey = redisOptions.Value.InstanceName + SignalingRedisKeys.SessionEvents;
    }

    public string StreamKey { get; }

    public Task<IReadOnlyList<RedisStreamEntry<RedisSessionRecord>>> ReadAsync(string position, CancellationToken cancellationToken) =>
        _redis.ReadStreamAsync<RedisSessionRecord>(SignalingRedisKeys.SessionEvents, "session", position, 100, cancellationToken);

    public Task<string> RegisterReaderAsync(string readerId, CancellationToken cancellationToken) =>
        ExecuteAsync<string>(SignalingRedisScripts.SessionStreamReader,
            new { action = "register", readerId, lease = (long)_options.StreamReaderLease.TotalMilliseconds }, cancellationToken);

    public Task AdvanceReaderAsync(string readerId, string position, CancellationToken cancellationToken) =>
        ExecuteAsync<string>(SignalingRedisScripts.SessionStreamReader,
            new { action = "advance", readerId, position, lease = (long)_options.StreamReaderLease.TotalMilliseconds }, cancellationToken);

    public Task RemoveReaderAsync(string readerId, CancellationToken cancellationToken) =>
        ExecuteAsync<string>(SignalingRedisScripts.SessionStreamReader, new { action = "remove", readerId }, cancellationToken);

    public Task ConfirmHistoryAsync(IReadOnlyCollection<SessionSnapshotCleanup> snapshots, CancellationToken cancellationToken) =>
        ExecuteAsync<int>(SignalingRedisScripts.ConfirmSessionHistory, new
        {
            snapshots = snapshots.Select(item => new { item.SessionId, item.Position }).ToArray(),
            retention = (long)_options.CompletedSnapshotRetention.TotalMilliseconds
        }, cancellationToken);

    public Task<int> CleanupAsync(CancellationToken cancellationToken) =>
        ExecuteAsync<int>(SignalingRedisScripts.CleanupSessionSnapshots, new { }, cancellationToken);

    private Task<T> ExecuteAsync<T>(string script, object data, CancellationToken cancellationToken) =>
        _redis.ExecuteScriptAsync<T>(script, SignalingRedisKeys.SessionStreamKeys, [], data, cancellationToken);
}
