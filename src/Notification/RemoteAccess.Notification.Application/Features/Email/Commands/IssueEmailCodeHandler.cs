using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed class IssueEmailCodeHandler(EmailCodeGenerator codes, IEmailCodeStore store)
    : IRequestHandler<IssueEmailCodeCommand, bool>
{
    public Task<bool> Handle(IssueEmailCodeCommand command, CancellationToken cancellationToken)
    {
        var message = command.Request;
        var code = codes.Create(message.OperationId, message.UserId, message.Email);
        return store.Reserve(message, codes.Digest(message.UserId, message.Email, code), cancellationToken);
    }
}
