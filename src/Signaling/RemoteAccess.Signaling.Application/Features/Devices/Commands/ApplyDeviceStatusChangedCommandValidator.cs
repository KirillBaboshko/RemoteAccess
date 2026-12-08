using FluentValidation;
using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public sealed class ApplyDeviceStatusChangedCommandValidator : AbstractValidator<ApplyDeviceStatusChangedCommand>
{
    public ApplyDeviceStatusChangedCommandValidator()
    {
        RuleFor(x => x.EventId).NotEmpty().WithMessage(ValidationErrorMessages.EventRequired);
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceRequired);
        RuleFor(x => x.StatusVersion).GreaterThan(0).WithMessage(ValidationErrorMessages.DeviceStatusVersionInvalid);
    }
}
