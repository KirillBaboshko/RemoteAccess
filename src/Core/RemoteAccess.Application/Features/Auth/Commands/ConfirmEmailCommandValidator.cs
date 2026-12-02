using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Users.Commands;

public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator() =>
        RuleFor(x => x.Code).NotEmpty().WithMessage(ValidationErrorMessages.EmailCodeInvalid)
            .Matches(@"\A[0-9]{6}\z").WithMessage(ValidationErrorMessages.EmailCodeInvalid);
}
