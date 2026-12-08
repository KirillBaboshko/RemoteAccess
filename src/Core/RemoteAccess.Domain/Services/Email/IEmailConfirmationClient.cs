namespace RemoteAccess.Domain.Services.Email;

public interface IEmailConfirmationClient
{
    Task<bool> QueueAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<bool> VerifyAsync(Guid userId, string email, Guid ticketId, string code, CancellationToken cancellationToken);
}

public sealed class ConfirmationUnavailableException(Exception inner)
    : Exception(Models.Ecxeptions.ValidationErrorMessages.ConfirmationUnavailable, inner);
public sealed class ConfirmationRateLimitedException()
    : Exception(Models.Ecxeptions.ValidationErrorMessages.ConfirmationRateLimited);
public sealed class EmailAlreadyRegisteredException()
    : Exception(Models.Ecxeptions.ValidationErrorMessages.EmailAlreadyRegistered);
