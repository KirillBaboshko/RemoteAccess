using MediatR;
using RemoteAccess.Data.DataProviders.Devices;
using RemoteAccess.Data.DataProviders.Devices.Model;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Security;
using RemoteAccess.Domain.Services.Devices;

namespace RemoteAccess.Application.Features.Devices.Queries;

public sealed class SearchDevicesHandler : IRequestHandler<SearchDevicesQuery, List<DeviceLookupModel>>
{
    private readonly IDeviceDataProvider _devicesDataProvider;
    private readonly IRequestLimiter _limiter;
    private readonly DeviceSecurityOptions _options;

    public SearchDevicesHandler(IDeviceDataProvider devicesDataProvider, IRequestLimiter limiter, IOptions<DeviceSecurityOptions> options)
    {
        _devicesDataProvider = devicesDataProvider;
        _limiter = limiter;
        _options = options.Value;
    }

    public async Task<List<DeviceLookupModel>> Handle(SearchDevicesQuery request, CancellationToken cancellationToken)
    {
        await _limiter.EnsureAllowedAsync($"device-search:{request.UserId:D}", _options.SearchesPerMinute,
            TimeSpan.FromMinutes(1), cancellationToken);
        return await _devicesDataProvider.SearchDevices(Guid.ParseExact(request.Search.Trim(), "D"), request.Page, request.PageSize, cancellationToken);
    }
}
