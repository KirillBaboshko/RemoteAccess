namespace RemoteAccess.Domain.Services.Passwords;

public interface IPasswordHashProvider
{
    string Hash(string password);
    PasswordVerificationOutcome Verify(string password, string passwordHash, string? legacySalt);
}
