namespace RemoteAccess.Domain.Services.Devices;

public sealed class DeviceSecurityOptions
{
    public int SearchesPerMinute { get; set; } = 30;
    public int RegistrationsPerMinute { get; set; } = 10;
    public int AgentCredentialUpdatesPerMinute { get; set; } = 10;
}
