using MassTransit;
using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Features.Email.Commands;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class DeliverEmailCodeConsumer(ISender sender) : IConsumer<DeliverEmailCode>
{
    public Task Consume(ConsumeContext<DeliverEmailCode> context) => sender.Send(new DeliverEmailCodeCommand(context.Message), context.CancellationToken);
}
