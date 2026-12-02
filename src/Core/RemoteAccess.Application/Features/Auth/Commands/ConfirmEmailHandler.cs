using AutoMapper;
using MediatR;
using RemoteAccess.Application.Features.Users.Models;
using RemoteAccess.Data.DataProviders.Users.Model;
using RemoteAccess.Domain.Models.Ecxeptions;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Users.Commands;

public sealed class ConfirmEmailHandler(IUsersRepository users, IEmailConfirmationClient notifications,
    ITokenIssuer tokens, IMapper mapper) : IRequestHandler<ConfirmEmailCommand, AuthResult?>
{
    public async Task<AuthResult?> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null || user.UserEmail.Email != request.Email)
            throw new UnauthorizedAccessException(ValidationErrorMessages.ConfirmationTicketInvalid);
        if (user.IsEmailConfirmed) return null;

        if (!await notifications.VerifyAsync(user.Id, request.Email, request.TicketId, request.Code, cancellationToken))
            throw new InvalidOperationException(ValidationErrorMessages.EmailCodeInvalid);
        if (!await users.TryConfirmEmailAsync(user, cancellationToken)) return null;
        return new AuthResult(mapper.Map<UserShortModel>(user), tokens.CreateAccessToken(user));
    }
}
