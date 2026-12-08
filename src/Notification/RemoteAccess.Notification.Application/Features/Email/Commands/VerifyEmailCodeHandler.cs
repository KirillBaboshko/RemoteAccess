using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed class VerifyEmailCodeHandler(EmailCodeGenerator codes, IEmailCodeStore store)
    : IRequestHandler<VerifyEmailCodeCommand, EmailCodeStatus>
{
    public Task<EmailCodeStatus> Handle(VerifyEmailCodeCommand command, CancellationToken cancellationToken)
    {
        var message = command.Request;
        return store.Verify(message, codes.Digest(message.UserId, message.Email, message.Code), cancellationToken);
    }
}
