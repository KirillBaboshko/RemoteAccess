namespace RemoteAccess.Data.DataProviders.Devices.Model;

public record DeviceAccessModel(bool IsOwner, string Name, bool IsOnline, long StatusVersion, long AgentVersion, bool IsAgentEnabled);
