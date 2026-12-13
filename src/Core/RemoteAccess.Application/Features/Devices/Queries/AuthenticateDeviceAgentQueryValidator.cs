using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Queries;

public sealed class AuthenticateDeviceAgentQueryValidator : AbstractValidator<AuthenticateDeviceAgentQuery>
{
    public AuthenticateDeviceAgentQueryValidator()
    {
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceIdRequired);
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
        RuleFor(x => x.DeviceKey).Must(Common.Security.DeviceKey.IsValid).WithMessage(ValidationErrorMessages.DeviceKeyInvalid);
    }
}
