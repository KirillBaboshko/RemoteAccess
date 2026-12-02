using MediatR;
using Microsoft.AspNetCore.Identity;
using RemoteAccess.Application.Features.Users.Models;
using RemoteAccess.Common.Data;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Users.Commands;

public sealed class RegisterUserHandler(IUsersRepository users, IUnitOfWork unitOfWork, IPasswordHasher<User> hasher,
    ITokenIssuer tokens, IEmailConfirmationClient notifications) : IRequestHandler<RegisterUserCommand, EmailConfirmationRequired>
{
    // EF InMemory does not enforce a unique email index across concurrent requests.
    private static readonly SemaphoreSlim RegistrationLock = new(1);

    public async Task<EmailConfirmationRequired> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.DataInfo.Login);
        user.SetPassword(hasher, request.DataInfo.Password);
        await RegistrationLock.WaitAsync(cancellationToken);
        try
        {
            if (await users.ExistsByEmailAsync(user.UserEmail.Email, cancellationToken))
                throw new EmailAlreadyRegisteredException();
            await users.CreateAsync(user, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            RegistrationLock.Release();
        }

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
