using System.Diagnostics;
using FluentValidation;
using global::Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RemoteAccess.Common.EntityFrameworkCore.Data;
using RemoteAccess.Common.Errors;

namespace RemoteAccess.Common.AspNetCore.Errors;

internal sealed record ErrorResponse(ErrorKind Kind, string Code, string Message,
    IReadOnlyDictionary<string, string[]>? Errors = null)
{
    public int StatusCode => Kind switch
    {
        ErrorKind.Validation => 400,
        ErrorKind.Unauthorized => 401,
        ErrorKind.Forbidden => 403,
        ErrorKind.NotFound => 404,
        ErrorKind.Conflict => 409,
        ErrorKind.RateLimited => 429,
        ErrorKind.Unavailable => 503,
        _ => 500
    };

    public static ErrorResponse From(Exception error) => error switch
    {
        ApplicationErrorException expected => new(expected.Kind, expected.Code, expected.Message, expected.Errors),
        ValidationException validation => new(ErrorKind.Validation, ErrorCodes.ValidationFailed,
            ValidationErrorMessages.RequestInvalid, validation.Errors.GroupBy(failure => failure.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).Distinct().ToArray())),
        BadHttpRequestException => new(ErrorKind.Validation, ErrorCodes.ValidationFailed, ValidationErrorMessages.RequestInvalid),
        UnauthorizedAccessException => new(ErrorKind.Unauthorized, ErrorCodes.Unauthorized, ValidationErrorMessages.Unauthorized),
        _ when error.IsDatabaseUnavailable() => new(ErrorKind.Unavailable, "database_unavailable", ValidationErrorMessages.DatabaseUnavailable),
        RpcException rpc when rpc.StatusCode is global::Grpc.Core.StatusCode.Unavailable or global::Grpc.Core.StatusCode.DeadlineExceeded =>
            new(ErrorKind.Unavailable, ErrorCodes.Unavailable, ValidationErrorMessages.Unavailable),
        _ => new(ErrorKind.Unexpected, ErrorCodes.Unexpected, ValidationErrorMessages.Unexpected)
    };

    public static string GetTraceId(HttpContext? context) =>
        Activity.Current?.TraceId.ToString() ?? context?.TraceIdentifier ?? Guid.NewGuid().ToString("N");

    public void Log(ILogger logger, Exception error, string traceId)
    {
        if (Kind == ErrorKind.Unexpected)
            logger.LogError(error, "Ошибка {ErrorCode}; TraceId: {TraceId}", Code, traceId);
        else if (Kind == ErrorKind.Unavailable)
            logger.LogWarning(error, "Сервис недоступен: {ErrorCode}; TraceId: {TraceId}", Code, traceId);
        else
            logger.LogInformation("Запрос отклонён: {ErrorCode}; TraceId: {TraceId}", Code, traceId);
    }
}
