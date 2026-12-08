namespace RemoteAccess.Common.Errors;

public static class ErrorCodes
{
    public const string ValidationFailed = "validation_failed";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string RateLimited = "rate_limited";
    public const string Unavailable = "service_unavailable";
    public const string Unexpected = "internal_error";

    public static string For(ErrorKind kind) => kind switch
    {
        ErrorKind.Validation => ValidationFailed,
        ErrorKind.Unauthorized => Unauthorized,
        ErrorKind.Forbidden => Forbidden,
        ErrorKind.NotFound => NotFound,
        ErrorKind.Conflict => Conflict,
        ErrorKind.RateLimited => RateLimited,
        ErrorKind.Unavailable => Unavailable,
        _ => Unexpected
    };
}
