using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Infrastructure.Redis;

public static class SignalingRedisScripts
{
    private static readonly string Shared = ReadResource("Shared");
    private static readonly string StreamShared = ReadResource("StreamShared");

    public static string Connect { get; } = Load("Connect");
    public static string RegisterHost { get; } = Load("RegisterHost");
    public static string GetHostDeviceId { get; } = Load("GetHostDeviceId");
    public static string CreateSession { get; } = Load("CreateSession");
    public static string RespondToRequest { get; } = Load("RespondToRequest");
    public static string EndSession { get; } = Load("EndSession");
    public static string GetSession { get; } = Load("GetSession");
    public static string Disconnect { get; } = Load("Disconnect");
    public static string RenewLeases { get; } = Load("RenewLeases");
    public static string ExpireSessions { get; } = Load("ExpireSessions");
    public static string PrepareWebRtcMessage { get; } = Load("PrepareWebRtcMessage");
    public static string ReportConnectionState { get; } = Load("ReportConnectionState");
    public static string GetDeviceAvailability { get; } = Load("GetDeviceAvailability");
    public static string UpdateDeviceStatus { get; } = Load("UpdateDeviceStatus");
    public static string SessionStreamReader { get; } = LoadStream("SessionStreamReader");
    public static string ConfirmSessionHistory { get; } = LoadStream("ConfirmSessionHistory");
    public static string CleanupSessionSnapshots { get; } = LoadStream("CleanupSessionSnapshots");

    private static string Load(string name) => Shared + "\n" + ReadResource(name);
    private static string LoadStream(string name) => StreamShared + "\n" + ReadResource(name);

    private static string ReadResource(string name)
    {
        using var stream = typeof(SignalingRedisScripts).Assembly.GetManifestResourceStream(
            $"RemoteAccess.Signaling.Infrastructure.Redis.Scripts.{name}.lua")
            ?? throw new InvalidOperationException(string.Format(ValidationErrorMessages.RedisScriptMissing, name));
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
