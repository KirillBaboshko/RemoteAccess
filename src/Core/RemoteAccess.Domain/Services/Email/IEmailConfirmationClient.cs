using RemoteAccess.Common.Errors;

namespace RemoteAccess.Domain.Services.Email;

public interface IEmailConfirmationClient
{
    Task<bool> QueueAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<bool> VerifyAsync(Guid userId, string email, Guid ticketId, string code, CancellationToken cancellationToken);
}

public sealed class ConfirmationUnavailableException(Exception inner)
    : ApplicationErrorException(ErrorKind.Unavailable, Models.Ecxeptions.ValidationErrorMessages.ConfirmationUnavailable,
        "confirmation_unavailable", inner);
public sealed class ConfirmationRateLimitedException()
    : ApplicationErrorException(ErrorKind.RateLimited, Models.Ecxeptions.ValidationErrorMessages.ConfirmationRateLimited,
        "confirmation_rate_limited");
public sealed class EmailAlreadyRegisteredException()
    : ApplicationErrorException(ErrorKind.Conflict, Models.Ecxeptions.ValidationErrorMessages.EmailAlreadyRegistered,
        "email_already_registered");
