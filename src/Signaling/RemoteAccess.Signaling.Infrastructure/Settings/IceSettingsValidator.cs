using FluentValidation;
using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Infrastructure.Settings;

public sealed class IceSettingsValidator : AbstractValidator<IceSettings>
{
    public IceSettingsValidator()
    {
        RuleFor(x => x.KeyId).NotEmpty().WithMessage(ValidationErrorMessages.CloudflareTurnKeyRequired)
            .Must(value => value is not null && value.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_'))
            .WithMessage(ValidationErrorMessages.CloudflareTurnKeyRequired);
        RuleFor(x => x.ApiToken).NotEmpty().WithMessage(ValidationErrorMessages.CloudflareTurnTokenRequired)
            .Must(value => value is not null && !value.Any(char.IsWhiteSpace))
            .WithMessage(ValidationErrorMessages.CloudflareTurnTokenRequired);
        RuleFor(x => x.CredentialLifetime).InclusiveBetween(TimeSpan.FromMinutes(1), TimeSpan.FromHours(48))
            .WithMessage(ValidationErrorMessages.TurnLifetimeInvalid);
        RuleFor(x => x.CacheLifetime).GreaterThan(TimeSpan.Zero)
            .LessThanOrEqualTo(x => x.CredentialLifetime / 2)
            .WithMessage(ValidationErrorMessages.IceCacheLifetimeInvalid);
        RuleFor(x => x.Timeout).InclusiveBetween(TimeSpan.FromMilliseconds(1), TimeSpan.FromSeconds(30))
            .WithMessage(ValidationErrorMessages.IceTimeoutInvalid);
    }
}
