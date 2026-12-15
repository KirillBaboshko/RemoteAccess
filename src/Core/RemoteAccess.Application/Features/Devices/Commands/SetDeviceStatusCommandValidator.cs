using FluentValidation;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class SetDeviceStatusCommandValidator : AbstractValidator<SetDeviceStatusCommand>
{
    public SetDeviceStatusCommandValidator()
    {
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceIdRequired);
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
        RuleFor(x => x.Device).NotNull().WithMessage(ValidationErrorMessages.RequestInvalid);
        When(x => x.Device is not null, () =>
            RuleFor(x => x.Device.Status).Must(status => status is DeviceStatus.Online or DeviceStatus.Offline)
                .WithMessage(ValidationErrorMessages.DeviceStatusInvalid));
    }
}
