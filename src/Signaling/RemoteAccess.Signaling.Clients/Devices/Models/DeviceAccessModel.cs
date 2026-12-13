namespace RemoteAccess.Signaling.Clients.Devices.Models;

public record DeviceAccessModel(bool IsOwner, string Name, bool IsOnline, long StatusVersion, long AgentVersion, bool IsAgentEnabled);
