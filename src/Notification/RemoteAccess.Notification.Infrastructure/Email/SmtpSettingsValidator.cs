using FluentValidation;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Infrastructure.Email;

public sealed class SmtpSettingsValidator : AbstractValidator<SmtpSettings>
{
    public SmtpSettingsValidator()
    {
        RuleFor(x => x.Host).NotEmpty().WithMessage(ValidationErrorMessages.SmtpSettingsInvalid);
        RuleFor(x => x.Port).InclusiveBetween(1, 65535).WithMessage(ValidationErrorMessages.SmtpSettingsInvalid);
        RuleFor(x => x.From).Must(value => System.Net.Mail.MailAddress.TryCreate(value, out _))
            .WithMessage(ValidationErrorMessages.SmtpSettingsInvalid);
        RuleFor(x => x.FromName).NotEmpty().WithMessage(ValidationErrorMessages.SmtpSettingsInvalid);
    }
}
