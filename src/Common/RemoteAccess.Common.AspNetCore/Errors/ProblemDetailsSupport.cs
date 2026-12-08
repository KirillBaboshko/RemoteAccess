using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RemoteAccess.Common.Errors;

namespace RemoteAccess.Common.AspNetCore.Errors;

internal static class ProblemDetailsSupport
{
    public static ProblemDetails Create(ErrorResponse error, HttpContext context)
    {
        ProblemDetails problem = error.Errors is null
            ? new ProblemDetails()
            : new ValidationProblemDetails(error.Errors.ToDictionary(pair => pair.Key, pair => pair.Value));
        problem.Status = error.StatusCode;
        problem.Detail = error.Message;
        problem.Extensions["code"] = error.Code;
        Complete(problem, context);
        return problem;
    }

    public static void Complete(ProblemDetails problem, HttpContext context)
    {
        var status = problem.Status ?? context.Response.StatusCode;
        var (code, title) = status switch
        {
            400 => (ErrorCodes.ValidationFailed, ValidationErrorMessages.RequestInvalid),
            401 => (ErrorCodes.Unauthorized, ValidationErrorMessages.Unauthorized),
            403 => (ErrorCodes.Forbidden, ValidationErrorMessages.Forbidden),
            404 => (ErrorCodes.NotFound, ValidationErrorMessages.NotFound),
            405 => ("method_not_allowed", ValidationErrorMessages.MethodNotAllowed),
            406 => ("not_acceptable", ValidationErrorMessages.NotAcceptable),
            409 => (ErrorCodes.Conflict, ValidationErrorMessages.Conflict),
            413 => ("request_too_large", ValidationErrorMessages.RequestTooLarge),
            415 => ("unsupported_media_type", ValidationErrorMessages.UnsupportedMediaType),
            429 => (ErrorCodes.RateLimited, ValidationErrorMessages.RateLimited),
            503 => (ErrorCodes.Unavailable, ValidationErrorMessages.Unavailable),
            _ => (ErrorCodes.Unexpected, ValidationErrorMessages.Unexpected)
        };
        problem.Status = status;
        problem.Type = "about:blank";
        problem.Title = title;
        problem.Instance = context.Request.Path;
        problem.Extensions.TryAdd("code", code);
        problem.Extensions["traceId"] = ErrorResponse.GetTraceId(context);
    }

    public static async Task Write(HttpContext context, ProblemDetails problem, IProblemDetailsService service,
        CancellationToken cancellationToken)
    {
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        if (!await service.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem }))
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json",
                cancellationToken: cancellationToken);
    }
}
