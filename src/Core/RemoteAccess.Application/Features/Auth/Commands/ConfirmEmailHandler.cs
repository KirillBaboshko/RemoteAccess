using AutoMapper;
using MediatR;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Application.Features.Auth.Models;
using RemoteAccess.Data.DataProviders.Users.Model;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed class ConfirmEmailHandler(IUsersRepository users, IEmailConfirmationClient notifications,
    IUnitOfWork unitOfWork, ITokenIssuer tokens, IMapper mapper) : IRequestHandler<ConfirmEmailCommand, AuthResult?>
{
    public async Task<AuthResult?> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null || user.UserEmail.Email != request.Email)
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.ConfirmationTicketInvalid,
                "confirmation_ticket_invalid");
        if (user.IsEmailConfirmed) return null;

        if (!await notifications.VerifyAsync(user.Id, request.Email, request.TicketId, request.Code, cancellationToken))
            throw new ApplicationErrorException(ErrorKind.Validation, ValidationErrorMessages.EmailCodeInvalid,
                "email_code_invalid");
        user.ConfirmEmail();
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UnitOfWorkConcurrencyException)
        {
            if (await users.IsEmailConfirmedAsync(user.Id, request.Email, cancellationToken)) return null;
            throw;
        }
        return new AuthResult(mapper.Map<UserShortModel>(user), tokens.CreateAccessToken(user));
    }
}
