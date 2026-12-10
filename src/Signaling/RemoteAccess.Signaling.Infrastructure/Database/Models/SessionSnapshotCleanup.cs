namespace RemoteAccess.Signaling.Infrastructure.Database.Models;

public sealed class SessionSnapshotCleanup
{
    public string StreamKey { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
}
