using System.Net;
using System.Net.Mail;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Infrastructure.Email;

public sealed class SmtpEmailSender(SmtpSettings settings) : IEmailSender
{
    public async Task SendCode(string email, string code, CancellationToken ct)
    {
        using var client = new SmtpClient(settings.Host, settings.Port) { EnableSsl = settings.EnableSsl };
        if (!string.IsNullOrEmpty(settings.Username))
            client.Credentials = new NetworkCredential(settings.Username, settings.Password);
        using var message = new MailMessage(new MailAddress(settings.From, settings.FromName), new MailAddress(email))
        {
            Subject = "Подтверждение почты RemoteAccess",
            Body = $"Ваш код подтверждения: {code}. Если вы не регистрировались в RemoteAccess, проигнорируйте это письмо."
        };
        await client.SendMailAsync(message, ct);
    }
}
