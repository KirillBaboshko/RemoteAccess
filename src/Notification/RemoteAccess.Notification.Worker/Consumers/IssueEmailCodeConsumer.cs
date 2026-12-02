using MassTransit;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class IssueEmailCodeConsumer(EmailCodeService codes) : IConsumer<IssueEmailCode>
{
    public async Task Consume(ConsumeContext<IssueEmailCode> context)
    {
        var message = context.Message;
        var accepted = await codes.Reserve(message, context.CancellationToken);
        if (accepted)
        {
            var endpoint = await context.GetSendEndpoint(new Uri("queue:" + EmailConfirmationQueues.Deliver));
            await endpoint.Send(new DeliverEmailCode(message.OperationId, message.UserId, message.Email), context.CancellationToken);
        }
        await context.RespondAsync(new EmailCodeReply(accepted ? EmailCodeStatus.Queued : EmailCodeStatus.RateLimited));
    }
}
