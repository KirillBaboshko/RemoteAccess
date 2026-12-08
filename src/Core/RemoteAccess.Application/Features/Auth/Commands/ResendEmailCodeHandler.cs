using MediatR;
using RemoteAccess.Domain.Models.Ecxeptions;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Email;
using ApplicationErrorException = RemoteAccess.Common.Errors.ApplicationErrorException;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed class ResendEmailCodeHandler(IUsersRepository users, IEmailConfirmationClient notifications)
    : IRequestHandler<ResendEmailCodeCommand>
{
    public async Task Handle(ResendEmailCodeCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null || user.UserEmail.Email != request.Email || user.IsEmailConfirmed)
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.ConfirmationTicketInvalid,
                "confirmation_ticket_invalid");
        if (!await notifications.QueueAsync(user.Id, request.Email, cancellationToken))
            throw new ConfirmationRateLimitedException();
    }
}
