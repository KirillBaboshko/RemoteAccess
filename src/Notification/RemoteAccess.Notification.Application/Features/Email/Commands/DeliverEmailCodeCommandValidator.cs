using FluentValidation;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed class DeliverEmailCodeCommandValidator : AbstractValidator<DeliverEmailCodeCommand>
{
    public DeliverEmailCodeCommandValidator()
    {
        RuleFor(x => x.Request).NotNull().WithMessage(ValidationErrorMessages.RequestRequired);
        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.OperationId).NotEmpty().WithMessage(ValidationErrorMessages.OperationRequired);
            RuleFor(x => x.Request.UserId).NotEmpty().WithMessage(ValidationErrorMessages.UserRequired);
            RuleFor(x => x.Request.Email).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationErrorMessages.EmailInvalid)
                .EmailAddress().WithMessage(ValidationErrorMessages.EmailInvalid)
                .MaximumLength(256).WithMessage(ValidationErrorMessages.EmailInvalid)
                .Must(email => System.Net.Mail.MailAddress.TryCreate(email, out var address) &&
                    address.Address == email && !email.Any(char.IsControl))
                .WithMessage(ValidationErrorMessages.EmailInvalid);
        });
    }
}
