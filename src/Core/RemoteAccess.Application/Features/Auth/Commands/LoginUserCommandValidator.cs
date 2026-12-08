using FluentValidation;
using RemoteAccess.Application.Features.Auth.Models;

namespace RemoteAccess.Application.Features.Auth.Commands
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.DataInfo)
                .NotNull().WithMessage(RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages.RequestInvalid)
                .SetValidator(AuthDataInfoValidator.Default);
        }
    }
}
