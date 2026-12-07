using FluentValidation;

namespace RemoteAccess.Notification.Application.Email;

public sealed class EmailCodeOptionsValidator : AbstractValidator<EmailCodeOptions>
{
    public EmailCodeOptionsValidator()
    {
        RuleFor(x => x.Secret).NotEmpty().WithMessage(ValidationErrorMessages.SettingsInvalid).MinimumLength(32).WithMessage(ValidationErrorMessages.SettingsInvalid);
        RuleFor(x => x.LifetimeSeconds).GreaterThan(0).WithMessage(ValidationErrorMessages.SettingsInvalid);
        RuleFor(x => x.ResendSeconds).GreaterThan(0).LessThanOrEqualTo(x => x.LifetimeSeconds)
            .WithMessage(ValidationErrorMessages.SettingsInvalid);
        RuleFor(x => x.MaxAttempts).GreaterThan(0).WithMessage(ValidationErrorMessages.SettingsInvalid);
        RuleFor(x => x.DeliveryTimeoutSeconds).InclusiveBetween(1, 60)
            .WithMessage(ValidationErrorMessages.DeliveryTimeoutInvalid);
    }
}
