using RemoteAccess.Contracts.Notification;

namespace RemoteAccess.Notification.Application.Email;

public interface IEmailCodeStore
{
    Task<bool> Reserve(IssueEmailCode message, string digest, CancellationToken ct);
    Task<bool> NeedsDelivery(DeliverEmailCode message, CancellationToken ct);
    Task MarkDelivered(DeliverEmailCode message, CancellationToken ct);
    Task<EmailCodeStatus> Verify(VerifyEmailCode message, string digest, CancellationToken ct);
}
