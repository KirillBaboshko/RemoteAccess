namespace RemoteAccess.Signaling.Infrastructure.Settings;

public sealed class IceSettings
{
    public string KeyId { get; init; } = string.Empty;
    public string ApiToken { get; init; } = string.Empty;
    public TimeSpan CredentialLifetime { get; init; } = TimeSpan.FromHours(1);
    public TimeSpan CacheLifetime { get; init; } = TimeSpan.FromMinutes(1);
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(5);
}
