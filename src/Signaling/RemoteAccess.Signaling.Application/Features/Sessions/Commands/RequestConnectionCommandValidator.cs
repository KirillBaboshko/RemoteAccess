using FluentValidation;
using RemoteAccess.Signaling.Application.Models;
using RemoteAccess.Signaling.Domain.Exceptions;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;

namespace RemoteAccess.Signaling.Application.Features.Sessions.Commands;

public sealed class RequestConnectionCommandValidator : AbstractValidator<RequestConnectionCommand>
{
    public RequestConnectionCommandValidator()
    {
        RuleFor(x => x.Caller).NotNull().WithMessage(ValidationErrorMessages.CallerRequired)
            .SetValidator(SignalingCallerValidator.Default);
        RuleFor(x => x.Request).NotNull().WithMessage(ValidationErrorMessages.ConnectionRequestRequired)
            .SetValidator(ConnectionRequestValidator.Default);
    }
}
