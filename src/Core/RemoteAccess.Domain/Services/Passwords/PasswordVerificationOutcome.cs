namespace RemoteAccess.Domain.Services.Passwords;

public enum PasswordVerificationOutcome
{
    Failed,
    Success,
    SuccessRehashNeeded
}
