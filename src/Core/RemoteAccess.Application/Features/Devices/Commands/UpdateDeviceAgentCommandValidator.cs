using FluentValidation;
using RemoteAccess.Application.Features.Devices.Models;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class UpdateDeviceAgentCommandValidator : AbstractValidator<UpdateDeviceAgentCommand>
{
    public UpdateDeviceAgentCommandValidator()
    {
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceIdRequired);
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
        RuleFor(x => x.Credentials).NotNull().WithMessage(ValidationErrorMessages.RequestInvalid)
            .SetValidator(new DeviceAgentCredentialsRequestValidator());
    }
}
