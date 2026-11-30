using MediatR;
using RemoteAccess.Data.DataProviders.Devices.Model;

namespace RemoteAccess.Application.Features.Devices.Queries;

public record SearchDevicesQuery(string Search, int Page = 1, int PageSize = 20) : IRequest<List<DeviceModel>>;
