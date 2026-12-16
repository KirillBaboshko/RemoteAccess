namespace RemoteAccess.Contracts.Core.Devices;

public static class DeviceStatusQueues
{
    public const string Changed = "signaling.device-status";
}

public sealed record DeviceStatusChanged(Guid EventId, Guid DeviceId, long StatusVersion, bool IsOnline,
    long AgentVersion, bool IsAgentEnabled);
