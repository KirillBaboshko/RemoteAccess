using MassTransit;
using MediatR;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Features.Email.Commands;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class VerifyEmailCodeConsumer(ISender sender) : IConsumer<VerifyEmailCode>
{
    public async Task Consume(ConsumeContext<VerifyEmailCode> context) =>
        await context.RespondAsync(new EmailCodeReply(await sender.Send(new VerifyEmailCodeCommand(context.Message), context.CancellationToken)));
}
