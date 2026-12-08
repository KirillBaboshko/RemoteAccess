using MassTransit;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Domain.Services.Email;

namespace RemoteAccess.Infrastructure.Clients;

public sealed class EmailConfirmationClient(IBus bus)
    : IEmailConfirmationClient
{
    private readonly IRequestClient<IssueEmailCode> _issue = bus.CreateRequestClient<IssueEmailCode>(
        new Uri("queue:" + EmailConfirmationQueues.Issue));
    private readonly IRequestClient<VerifyEmailCode> _verify = bus.CreateRequestClient<VerifyEmailCode>(
        new Uri("queue:" + EmailConfirmationQueues.Verify));

    public async Task<bool> QueueAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var status = await Request(_issue, new IssueEmailCode(Guid.NewGuid(), userId, email), cancellationToken);
        return status switch
        {
            EmailCodeStatus.Queued => true,
            EmailCodeStatus.RateLimited => false,
            _ => throw new ConfirmationUnavailableException(new InvalidDataException())
        };
    }

    public async Task<bool> VerifyAsync(Guid userId, string email, Guid ticketId, string code, CancellationToken cancellationToken)
    {
        var status = await Request(_verify, new VerifyEmailCode(Guid.NewGuid(), ticketId, userId, email, code), cancellationToken);
        return status switch
        {
            EmailCodeStatus.Verified => true,
            EmailCodeStatus.Invalid => false,
            EmailCodeStatus.RateLimited => throw new ConfirmationRateLimitedException(),
            _ => throw new ConfirmationUnavailableException(new InvalidDataException())
        };
    }

    private static async Task<EmailCodeStatus> Request<T>(IRequestClient<T> client, T message, CancellationToken cancellationToken)
        where T : class
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            var response = await client.GetResponse<EmailCodeReply>(message, deadline.Token, RequestTimeout.After(s: 5))
                .WaitAsync(deadline.Token);
            return response.Message.Status;
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested &&
            error is MassTransitException or OperationCanceledException or TimeoutException)
        {
            throw new ConfirmationUnavailableException(error);
        }
    }
}
