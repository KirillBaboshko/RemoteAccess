using MassTransit;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class DeliverEmailCodeConsumer(EmailCodeService codes) : IConsumer<DeliverEmailCode>
{
    public Task Consume(ConsumeContext<DeliverEmailCode> context) => codes.Deliver(context.Message, context.CancellationToken);
}
