using System.Text.Json;
using global::Grpc.Core;
using global::Grpc.Core.Interceptors;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RemoteAccess.Common.AspNetCore.Errors;
using RemoteAccess.Common.Errors;

namespace RemoteAccess.Common.AspNetCore.Grpc;

public sealed class GrpcExceptionInterceptor(ILogger<GrpcExceptionInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request,
        ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !context.CancellationToken.IsCancellationRequested)
        {
            var error = ErrorResponse.From(exception);
            var traceId = ErrorResponse.GetTraceId(context.GetHttpContext());
            error.Log(logger, exception, traceId);
            var trailers = new Metadata { { ErrorMetadata.Code, error.Code }, { ErrorMetadata.TraceId, traceId } };
            if (error.Errors is not null)
            {
                var data = JsonSerializer.SerializeToUtf8Bytes(error.Errors);
                if (data.Length <= 4096) trailers.Add(ErrorMetadata.ValidationErrors, data);
            }
            throw new RpcException(new Status(ToStatus(error.Kind), error.Message), trailers);
        }
    }

    internal static StatusCode ToStatus(ErrorKind kind) => kind switch
    {
        ErrorKind.Validation => StatusCode.InvalidArgument,
        ErrorKind.Unauthorized => StatusCode.Unauthenticated,
        ErrorKind.Forbidden => StatusCode.PermissionDenied,
        ErrorKind.NotFound => StatusCode.NotFound,
        ErrorKind.Conflict => StatusCode.FailedPrecondition,
        ErrorKind.RateLimited => StatusCode.ResourceExhausted,
        ErrorKind.Unavailable => StatusCode.Unavailable,
        _ => StatusCode.Internal
    };
}
