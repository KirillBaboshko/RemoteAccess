namespace RemoteAccess.Notification.Infrastructure.Email;

public sealed class SmtpSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string From { get; set; } = "remoteaccess@localhost";
    public string FromName { get; set; } = "RemoteAccess";
    public bool EnableSsl { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}
