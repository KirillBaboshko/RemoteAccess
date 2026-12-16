using FluentValidation;
using RemoteAccess.Signaling.Application.Models;
using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Application.Features.Hosts.Commands;

public sealed class RegisterHostCommandValidator : AbstractValidator<RegisterHostCommand>
{
    public RegisterHostCommandValidator()
    {
        RuleFor(x => x.Caller).NotNull().WithMessage(ValidationErrorMessages.CallerRequired)
            .SetValidator(SignalingCallerValidator.Default);
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceRequired);
        RuleFor(x => x.DeviceKey).Must(Common.Security.DeviceKey.IsValid).WithMessage(ValidationErrorMessages.DeviceAgentRejected);
    }
}
