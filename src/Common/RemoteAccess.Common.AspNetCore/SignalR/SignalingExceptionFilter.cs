using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using RemoteAccess.Common.AspNetCore.Errors;

namespace RemoteAccess.Common.AspNetCore.SignalR;

public sealed class SignalingExceptionFilter(ILogger<SignalingExceptionFilter> logger) : IHubFilter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async ValueTask<object?> InvokeMethodAsync(HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        try
        {
            return await next(invocationContext);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !invocationContext.Context.ConnectionAborted.IsCancellationRequested)
        {
            var error = ErrorResponse.From(exception);
            var traceId = ErrorResponse.GetTraceId(invocationContext.Context.GetHttpContext());
            error.Log(logger, exception, traceId);
            throw new HubException(JsonSerializer.Serialize(new
            {
                code = error.Code,
                message = error.Message,
                traceId,
                errors = error.Errors
            }, JsonOptions));
        }
    }
}
