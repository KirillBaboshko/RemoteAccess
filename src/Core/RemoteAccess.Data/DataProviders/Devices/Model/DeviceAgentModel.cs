namespace RemoteAccess.Data.DataProviders.Devices.Model;

public record DeviceAgentModel(Guid DeviceId, Guid? RegistrationId, long AgentVersion, bool IsAgentEnabled);
