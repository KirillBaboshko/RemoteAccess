using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationErrorMessages.EmailInvalid)
            .EmailAddress().WithMessage(ValidationErrorMessages.EmailInvalid);
        RuleFor(x => x.TicketId).NotEmpty().WithMessage(ValidationErrorMessages.ConfirmationTicketInvalid);
        RuleFor(x => x.Code).NotEmpty().WithMessage(ValidationErrorMessages.EmailCodeInvalid)
            .Matches(@"\A[0-9]{6}\z").WithMessage(ValidationErrorMessages.EmailCodeInvalid);
    }
}
