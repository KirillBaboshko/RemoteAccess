using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Models;

public sealed class DeviceAgentCredentialsRequestValidator : AbstractValidator<DeviceAgentCredentialsRequest>
{
    public DeviceAgentCredentialsRequestValidator()
    {
        RuleFor(x => x.RegistrationId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceRegistrationIdRequired);
        RuleFor(x => x.DeviceKey).Must(Common.Security.DeviceKey.IsValid).WithMessage(ValidationErrorMessages.DeviceKeyInvalid);
        RuleFor(x => x.ExpectedAgentVersion).GreaterThanOrEqualTo(0).WithMessage(ValidationErrorMessages.DeviceAgentVersionInvalid);
    }
}
