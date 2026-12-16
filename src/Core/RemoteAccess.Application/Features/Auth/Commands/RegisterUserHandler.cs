using MediatR;
using RemoteAccess.Domain.Services.Passwords;
using RemoteAccess.Application.Features.Auth.Models;
using RemoteAccess.Common.Data;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed class RegisterUserHandler(IUsersRepository users, IUnitOfWork unitOfWork, IPasswordHashProvider hasher,
    ITokenIssuer tokens, IEmailConfirmationClient notifications) : IRequestHandler<RegisterUserCommand, EmailConfirmationRequired>
{
    public async Task<EmailConfirmationRequired> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.DataInfo.Login);
        user.SetPasswordHash(hasher.Hash(request.DataInfo.Password));
        if (await users.ExistsByEmailAsync(user.UserEmail.Email, cancellationToken))
            throw new EmailAlreadyRegisteredException();
        await users.CreateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var ticket = tokens.CreateConfirmationToken(user);
        try
        {
            var queued = await notifications.QueueAsync(user.Id, user.UserEmail.Email, cancellationToken);
            return new(ticket, queued);
        }
        catch (ConfirmationUnavailableException)
        {
            return new(ticket, false);
        }
    }
}
