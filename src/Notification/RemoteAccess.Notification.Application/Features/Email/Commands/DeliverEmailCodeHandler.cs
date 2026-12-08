using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed class DeliverEmailCodeHandler(EmailCodeGenerator codes, IEmailCodeStore store, IEmailSender sender,
    EmailCodeOptions options)
    : IRequestHandler<DeliverEmailCodeCommand, Unit>
{
    public async Task<Unit> Handle(DeliverEmailCodeCommand command, CancellationToken cancellationToken)
    {
        var message = command.Request;
        var deliveryId = Guid.NewGuid();
        if (!await store.TryBeginDelivery(message, deliveryId, cancellationToken))
            return Unit.Value;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(options.DeliveryTimeoutSeconds));
        try
        {
            await sender.SendCode(message.Email, codes.Create(message.OperationId, message.UserId, message.Email), timeout.Token);
        }
        catch
        {
            using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await store.ReleaseDelivery(message, deliveryId, cleanup.Token);
            throw;
        }

        await store.MarkDelivered(message, deliveryId, cancellationToken);
        return Unit.Value;
    }
}
