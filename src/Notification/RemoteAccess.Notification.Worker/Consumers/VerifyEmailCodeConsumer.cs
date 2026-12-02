using MassTransit;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Worker.Consumers;

public sealed class VerifyEmailCodeConsumer(EmailCodeService codes) : IConsumer<VerifyEmailCode>
{
    public async Task Consume(ConsumeContext<VerifyEmailCode> context) =>
        await context.RespondAsync(new EmailCodeReply(await codes.Verify(context.Message, context.CancellationToken)));
}
