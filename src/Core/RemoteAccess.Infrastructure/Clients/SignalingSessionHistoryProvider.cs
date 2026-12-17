using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Data;
using System.Text.Json;
using RemoteAccess.Common.Errors;
using RemoteAccess.Contracts.Signaling.Sessions;
using RemoteAccess.Data.DataProviders.Sessions;
using RemoteAccess.Data.DataProviders.Sessions.Model;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using RemoteAccess.Infrastructure.Settings;

namespace RemoteAccess.Infrastructure.Clients;

public sealed class SignalingSessionHistoryProvider : ISessionHistoryProvider
{
    private readonly SessionHistory.SessionHistoryClient _client;
    private readonly IHttpContextAccessor _http;
    private readonly SignalingApiSettings _settings;

    public SignalingSessionHistoryProvider(SessionHistory.SessionHistoryClient client, IHttpContextAccessor http,
        IOptions<SignalingApiSettings> settings)
    {
        _client = client;
        _http = http;
        _settings = settings.Value;
    }

    public async Task<PagedResult<SessionHistoryModel>> GetHistory(SessionHistoryFilter filter, CancellationToken cancellationToken)
    {
        var request = new GetSessionHistoryRequest
        {
            From = filter.From?.ToTimestamp(),
            To = filter.To?.ToTimestamp(),
            Page = filter.Page,
            PageSize = filter.PageSize
        };
        if (filter.DeviceId is { } deviceId) request.DeviceId = deviceId.ToString();
        if (filter.State is { } state)
        {
            request.State = state switch
            {
                SessionHistoryState.Rejected => HistoryState.Rejected,
                SessionHistoryState.Ended => HistoryState.Ended,
                SessionHistoryState.Expired => HistoryState.Expired,
                _ => throw new ApplicationErrorException(ErrorKind.Validation, ValidationErrorMessages.HistoryStateInvalid)
            };
        }

        var page = await Call(options => _client.GetListAsync(request, options), cancellationToken);
        return new(page.Items.Select(ToModel).ToList(), page.TotalCount, page.Page, page.PageSize);
    }

    public async Task<SessionHistoryModel?> GetById(Guid sessionId, CancellationToken cancellationToken)
    {
        var request = new GetSessionHistoryByIdRequest { SessionId = sessionId.ToString() };
        try
        {
            var item = await Call(options => _client.GetByIdAsync(request, options), cancellationToken);
            return ToModel(item);
        }
        catch (RpcException error) when (error.StatusCode == StatusCode.NotFound)
        {
            return null;
        }
    }

    private async Task<T> Call<T>(Func<CallOptions, AsyncUnaryCall<T>> send, CancellationToken cancellationToken)
    {
        var authorization = _http.HttpContext?.Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(authorization))
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.UserIdMissingFromToken);

        var options = new CallOptions(new Metadata { { "authorization", authorization } },
            DateTime.UtcNow.Add(_settings.Timeout), cancellationToken);
        try
        {
            using var call = send(options);
            return await call.ResponseAsync;
        }
        catch (RpcException error) when (error.StatusCode == StatusCode.Cancelled && cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(error.Message, error, cancellationToken);
        }
        catch (RpcException error) when (error.StatusCode == StatusCode.InvalidArgument)
        {
            IReadOnlyDictionary<string, string[]>? errors = null;
            if (error.Trailers.GetValueBytes(ErrorMetadata.ValidationErrors) is { } data)
            {
                try
                {
                    errors = JsonSerializer.Deserialize<Dictionary<string, string[]>>(data);
                }
                catch (JsonException)
                {
                    throw new SessionHistoryUnavailableException(error);
                }
            }
            throw new ApplicationErrorException(ErrorKind.Validation, error.Status.Detail,
                error.Trailers.GetValue(ErrorMetadata.Code), error) { Errors = errors };
        }
        catch (RpcException error) when (error.StatusCode == StatusCode.Unauthenticated)
        {
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.UserIdMissingFromToken,
                innerException: error);
        }
        catch (RpcException error) when (error.StatusCode == StatusCode.PermissionDenied)
        {
            throw new ApplicationErrorException(ErrorKind.Forbidden, Common.Errors.ValidationErrorMessages.Forbidden,
                innerException: error);
        }
        catch (RpcException error) when (error.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded)
        {
            throw new SessionHistoryUnavailableException(error);
        }
    }

    private static SessionHistoryModel ToModel(SessionHistoryItem item) => new(
        SessionId: Guid.Parse(item.SessionId),
        SourceUserId: Guid.Parse(item.SourceUserId),
        TargetUserId: Guid.Parse(item.TargetUserId),
        SourceDeviceId: item.HasSourceDeviceId ? Guid.Parse(item.SourceDeviceId) : null,
        TargetDeviceId: Guid.Parse(item.TargetDeviceId),
        State: item.State switch
        {
            HistoryState.Rejected => SessionHistoryState.Rejected,
            HistoryState.Ended => SessionHistoryState.Ended,
            HistoryState.Expired => SessionHistoryState.Expired,
            _ => throw new SessionHistoryUnavailableException(new InvalidDataException(ValidationErrorMessages.HistoryStateInvalid))
        },
        EndReason: item.HasEndReason ? item.EndReason : null,
        CreatedAt: item.CreatedAt.ToDateTime(),
        AcceptedAt: item.AcceptedAt?.ToDateTime(),
        ConnectedAt: item.ConnectedAt?.ToDateTime(),
        EndedAt: item.EndedAt?.ToDateTime(),
        DurationSeconds: item.HasDurationSeconds ? item.DurationSeconds : null);
}
