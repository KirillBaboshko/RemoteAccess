using FluentValidation;
using RemoteAccess.Signaling.Application.Models;
using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public sealed class WatchDevicesCommandValidator : AbstractValidator<WatchDevicesCommand>
{
    public WatchDevicesCommandValidator()
    {
        RuleFor(x => x.Caller).NotNull().WithMessage(ValidationErrorMessages.CallerRequired)
            .SetValidator(SignalingCallerValidator.Default);
        RuleFor(x => x.DeviceIds).Cascade(CascadeMode.Stop).NotNull().WithMessage(ValidationErrorMessages.RequestInvalid)
            .Must(ids => ids.Length <= 100 && ids.All(id => id != Guid.Empty) && ids.Distinct().Count() == ids.Length)
            .WithMessage(ValidationErrorMessages.DeviceSubscriptionInvalid);
    }
}
