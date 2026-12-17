using MediatR;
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

        using var deliveryTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deliveryTimeout.CancelAfter(TimeSpan.FromSeconds(options.DeliveryTimeoutSeconds));
        try
        {
            var code = codes.Create(message.OperationId, message.UserId, message.Email);
            await sender.SendCode(message.Email, code, deliveryTimeout.Token);
        }
        catch
        {
            using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await store.ReleaseDelivery(message, deliveryId, cleanupTimeout.Token);
            throw;
        }

        await store.MarkDelivered(message, deliveryId, cancellationToken);
        return Unit.Value;
    }
}
