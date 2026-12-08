namespace RemoteAccess.Notification.Application.Email;

public interface IEmailSender
{
    Task SendCode(string email, string code, CancellationToken ct);
}
