namespace RemoteAccess.Signaling.Infrastructure.Database.Models;

public sealed class SessionHistoryCheckpoint
{
    public string StreamKey { get; set; } = string.Empty;
    public string Position { get; set; } = "0-0";
}
