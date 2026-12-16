using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class RevokeDeviceAgentCommandValidator : AbstractValidator<RevokeDeviceAgentCommand>
{
    public RevokeDeviceAgentCommandValidator()
    {
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceIdRequired);
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
    }
}
