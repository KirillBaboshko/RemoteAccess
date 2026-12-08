using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace RemoteAccess.Common.AspNetCore.Errors;

public sealed class ApiExceptionHandler(IProblemDetailsService problems, ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
        {
            context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true;
        }

        var error = ErrorResponse.From(exception);
        error.Log(logger, exception, ErrorResponse.GetTraceId(context));
        await ProblemDetailsSupport.Write(context, ProblemDetailsSupport.Create(error, context), problems, cancellationToken);
        return true;
    }
}
