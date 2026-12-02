namespace RemoteAccess.Common.Security;

public static class EmailAuthentication
{
    public const string VerifiedClaim = "email_verified";
    public const string ConfirmationScheme = "EmailConfirmation";
    public static string ConfirmationAudience(string audience) => audience + "/email-confirmation";
}
