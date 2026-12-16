using System.Net;
using System.Net.Mail;
using System.Text;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Infrastructure.Email;

public sealed class SmtpEmailSender(SmtpSettings settings, EmailCodeOptions options) : IEmailSender
{
    public async Task SendCode(string email, string code, CancellationToken ct)
    {
        using var client = new SmtpClient(settings.Host, settings.Port) { EnableSsl = settings.EnableSsl };
        if (!string.IsNullOrEmpty(settings.Username))
            client.Credentials = new NetworkCredential(settings.Username, settings.Password);
        using var message = new MailMessage(new MailAddress(settings.From, settings.FromName), new MailAddress(email))
        {
            Subject = "ЛИНИЯ — подтверждение почты",
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            Body = EmailConfirmationTemplate.CreateText(code, options.LifetimeSeconds)
        };
        message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(
            EmailConfirmationTemplate.CreateHtml(code, options.LifetimeSeconds), Encoding.UTF8, "text/html"));
        await client.SendMailAsync(message, ct);
    }
}
