using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed class DeliverEmailCodeHandler(EmailCodeGenerator codes, IEmailCodeStore store, IEmailSender sender)
    : IRequestHandler<DeliverEmailCodeCommand, Unit>
{
    public async Task<Unit> Handle(DeliverEmailCodeCommand command, CancellationToken cancellationToken)
    {
        var message = command.Request;
        if (await store.NeedsDelivery(message, cancellationToken))
        {
            await sender.SendCode(message.Email, codes.Create(message.OperationId, message.UserId, message.Email), cancellationToken);
            await store.MarkDelivered(message, cancellationToken);
        }
        return Unit.Value;
    }
}
