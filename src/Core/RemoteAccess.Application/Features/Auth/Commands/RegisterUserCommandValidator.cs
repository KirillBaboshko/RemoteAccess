using FluentValidation;
using RemoteAccess.Application.Features.Auth.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteAccess.Application.Features.Auth.Commands
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.DataInfo.Login)
                .Must(email => System.Net.Mail.MailAddress.TryCreate(email, out var address)
                    && address.Address == email && !email.Any(char.IsControl))
                .When(x => x.DataInfo is not null)
                .WithMessage(RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages.EmailInvalid);
            RuleFor(x => x.DataInfo)
                .NotNull().WithMessage(RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages.RequestInvalid)
                .SetValidator(AuthDataInfoValidator.Default);
        }
    }
}
