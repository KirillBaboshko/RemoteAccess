namespace RemoteAccess.Signaling.Infrastructure.Redis.Models;

public sealed record LocalConnection(Guid UserId, string ConnectionId, string HostDeviceId = "")
{
    public long AgentVersion { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid[] WatchedDeviceIds { get; init; } = [];
}
