namespace RemoteAccess.Contracts.Notification;

public static class EmailConfirmationQueues
{
    public const string Issue = "notification.email.issue";
    public const string Verify = "notification.email.verify";
    public const string Deliver = "notification.email.deliver";
}

public sealed record IssueEmailCode(Guid OperationId, Guid UserId, string Email);
public sealed record DeliverEmailCode(Guid OperationId, Guid UserId, string Email);
public sealed record VerifyEmailCode(Guid OperationId, Guid TicketId, Guid UserId, string Email, string Code);
public sealed record EmailCodeReply(EmailCodeStatus Status);

public enum EmailCodeStatus { Queued, Verified, Invalid, RateLimited }
