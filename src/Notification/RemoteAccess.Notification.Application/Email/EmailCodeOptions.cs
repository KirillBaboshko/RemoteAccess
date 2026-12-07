namespace RemoteAccess.Notification.Application.Email;

public sealed class EmailCodeOptions
{
    public string Secret { get; set; } = string.Empty;
    public int LifetimeSeconds { get; set; } = 600;
    public int ResendSeconds { get; set; } = 60;
    public int MaxAttempts { get; set; } = 5;
    public int DeliveryTimeoutSeconds { get; set; } = 30;
}
