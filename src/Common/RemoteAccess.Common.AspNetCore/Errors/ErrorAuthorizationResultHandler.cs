using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using RemoteAccess.Common.AspNetCore.Grpc;
using RemoteAccess.Common.Errors;

namespace RemoteAccess.Common.AspNetCore.Errors;

internal sealed class ErrorAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _fallback = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (context.Request.ContentType?.StartsWith("application/grpc", StringComparison.OrdinalIgnoreCase) == true &&
            (authorizeResult.Challenged || authorizeResult.Forbidden))
        {
            var kind = authorizeResult.Challenged ? ErrorKind.Unauthorized : ErrorKind.Forbidden;
            if (authorizeResult.Challenged) await context.ChallengeAsync();
            context.Response.StatusCode = StatusCodes.Status200OK;
            context.Response.ContentType = "application/grpc";
            context.Response.Headers["grpc-status"] = ((int)GrpcExceptionInterceptor.ToStatus(kind)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            context.Response.Headers["grpc-message"] = Uri.EscapeDataString(kind == ErrorKind.Unauthorized
                ? ValidationErrorMessages.Unauthorized : ValidationErrorMessages.Forbidden);
            context.Response.Headers[ErrorMetadata.Code] = ErrorCodes.For(kind);
            context.Response.Headers[ErrorMetadata.TraceId] = ErrorResponse.GetTraceId(context);
            return;
        }

        await _fallback.HandleAsync(next, context, policy, authorizeResult);
    }
}
