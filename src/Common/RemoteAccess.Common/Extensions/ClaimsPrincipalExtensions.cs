using System.Security.Claims;
using RemoteAccess.Common.Security;
using ApplicationErrorException = RemoteAccess.Common.Errors.ApplicationErrorException;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Common.Extensions;

public static class ClaimsPrincipalExtensions
{
    public const string UserIdClaimType = "userId";

    public static Guid GetUserId(this ClaimsPrincipal user) =>
        TryGetNonEmptyUserId(user, out var userId)
            ? userId
            : throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.UserIdMissingFromToken);

    public static bool TryGetNonEmptyUserId(this ClaimsPrincipal? user, out Guid userId) =>
        TryParseUserId(user, out userId) && userId != Guid.Empty;

    private static bool TryParseUserId(ClaimsPrincipal? user, out Guid userId) =>
        Guid.TryParse(user?.FindFirst(UserIdClaimType)?.Value, out userId);
}
