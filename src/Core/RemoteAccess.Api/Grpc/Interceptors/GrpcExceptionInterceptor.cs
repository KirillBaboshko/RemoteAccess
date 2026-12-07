using FluentValidation;
using RemoteAccess.Common.EntityFrameworkCore.Data;
using Grpc.Core;
using Grpc.Core.Interceptors;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Api.Grpc.Interceptors;

public sealed class GrpcExceptionInterceptor : Interceptor
{
    private readonly ILogger<GrpcExceptionInterceptor> _logger;

    public GrpcExceptionInterceptor(ILogger<GrpcExceptionInterceptor> logger) => _logger = logger;

    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request,
        ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (Exception error) when (error.IsDatabaseUnavailable())
        {
            _logger.LogError(error, "База данных недоступна при вызове {Method}", context.Method);
            throw new RpcException(new Status(StatusCode.Unavailable, ValidationErrorMessages.DatabaseUnavailable));
        }
        catch (ValidationException error)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                string.Join("; ", error.Errors.Select(failure => failure.ErrorMessage))));
        }
        catch (Exception error) when (error is not RpcException && error is not OperationCanceledException)
        {
            _logger.LogError(error, "Ошибка метода gRPC {Method}", context.Method);
            throw new RpcException(new Status(StatusCode.Internal, ValidationErrorMessages.GrpcRequestFailed));
        }
    }
}
