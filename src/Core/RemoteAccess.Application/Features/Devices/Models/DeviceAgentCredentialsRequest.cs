namespace RemoteAccess.Application.Features.Devices.Models;

public record DeviceAgentCredentialsRequest(Guid RegistrationId, string DeviceKey, long ExpectedAgentVersion);
