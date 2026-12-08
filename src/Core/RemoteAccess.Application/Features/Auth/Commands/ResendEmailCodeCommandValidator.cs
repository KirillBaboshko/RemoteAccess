using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed class ResendEmailCodeCommandValidator : AbstractValidator<ResendEmailCodeCommand>
{
    public ResendEmailCodeCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserIdRequired);
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationErrorMessages.EmailInvalid)
            .EmailAddress().WithMessage(ValidationErrorMessages.EmailInvalid);
    }
}
