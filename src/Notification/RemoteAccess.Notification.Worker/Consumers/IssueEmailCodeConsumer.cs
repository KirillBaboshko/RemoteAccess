using MassTransit;
using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Features.Email.Commands;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class IssueEmailCodeConsumer(ISender sender) : IConsumer<IssueEmailCode>
{
    public async Task Consume(ConsumeContext<IssueEmailCode> context)
    {
        var message = context.Message;
        var accepted = await sender.Send(new IssueEmailCodeCommand(message), context.CancellationToken);
        if (accepted)
        {
            var endpoint = await context.GetSendEndpoint(new Uri("queue:" + EmailConfirmationQueues.Deliver));
            await endpoint.Send(new DeliverEmailCode(message.OperationId, message.UserId, message.Email), context.CancellationToken);
        }
        await context.RespondAsync(new EmailCodeReply(accepted ? EmailCodeStatus.Queued : EmailCodeStatus.RateLimited));
    }
}
