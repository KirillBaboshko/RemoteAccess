using RemoteAccess.Contracts.Notification;

namespace RemoteAccess.Notification.Application.Email;

public interface IEmailCodeStore
{
    Task<bool> Reserve(IssueEmailCode message, string digest, CancellationToken ct);
    Task<bool> TryBeginDelivery(DeliverEmailCode message, Guid deliveryId, CancellationToken ct);
    Task MarkDelivered(DeliverEmailCode message, Guid deliveryId, CancellationToken ct);
    Task ReleaseDelivery(DeliverEmailCode message, Guid deliveryId, CancellationToken ct);
    Task<EmailCodeStatus> Verify(VerifyEmailCode message, string digest, CancellationToken ct);
}
