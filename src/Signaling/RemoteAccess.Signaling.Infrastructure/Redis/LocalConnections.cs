using System.Collections.Concurrent;
using RemoteAccess.Signaling.Infrastructure.Redis.Models;
using RemoteAccess.Signaling.Domain.Exceptions;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Signaling.Infrastructure.Redis;
public sealed class LocalConnections
{
    public string NodeId { get; } = Guid.NewGuid().ToString("N");
    private readonly ConcurrentDictionary<string, LocalConnection> _connections = new();

    public void Add(Guid userId, string connectionId) => _connections.TryAdd(connectionId, new(userId, connectionId));
    public void RegisterHost(string connectionId, Guid deviceId, long agentVersion) =>
        Update(connectionId, connection => connection with { HostDeviceId = deviceId.ToString(), AgentVersion = agentVersion });
    public void Remove(string connectionId) => _connections.TryRemove(connectionId, out _);
    public bool Contains(string connectionId) => _connections.ContainsKey(connectionId);
    public void WatchDevices(Guid userId, string connectionId, Guid[] deviceIds) =>
        Update(connectionId, connection => connection.UserId == userId
                ? connection with { WatchedDeviceIds = deviceIds.ToArray() }
                : throw new SignalingException(ValidationErrorMessages.ConnectionRequired, ErrorKind.Forbidden, "connection_required"));

    private void Update(string connectionId, Func<LocalConnection, LocalConnection> update)
    {
        while (_connections.TryGetValue(connectionId, out var connection))
            if (_connections.TryUpdate(connectionId, update(connection), connection)) return;
        throw new SignalingException(ValidationErrorMessages.ConnectionRequired, ErrorKind.Conflict, "connection_required");
    }

    public IEnumerable<(string ConnectionId, Guid[] DeviceIds)> AvailabilityRecipients(Guid[] deviceIds)
    {
        foreach (var connection in _connections.Values)
        {
            var matches = deviceIds.Where(id => connection.WatchedDeviceIds.Contains(id)
                || connection.HostDeviceId == id.ToString()).Distinct().ToArray();
            if (matches.Length > 0) yield return (connection.ConnectionId, matches);
        }
    }
    public LocalConnection[] Registrations() => _connections.Values.ToArray();
}
