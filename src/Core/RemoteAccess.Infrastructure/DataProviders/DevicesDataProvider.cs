using Microsoft.EntityFrameworkCore;
using AutoMapper;
using RemoteAccess.Data.DataProviders.Devices;
using RemoteAccess.Data.DataProviders.Devices.Model;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Infrastructure.Database;

namespace RemoteAccess.Infrastructure.DataProviders;

/// <summary>
/// Провайдер данных для чтения информации об устройствах
/// </summary>
public class DevicesDataProvider : IDeviceDataProvider
{
    private readonly DbSet<Device> _devices;
    private readonly IMapper _mapper;
    private readonly IDeviceAvailabilityProvider _availability;

    public DevicesDataProvider(AppDbContext dbContext, IMapper mapper, IDeviceAvailabilityProvider availability)
    {
        _devices = dbContext.Set<Device>();
        _mapper = mapper;
        _availability = availability;
    }

    public async Task<List<DeviceModel>> GetDevicesByOwnerId(Guid ownerId, CancellationToken cancellationToken)
    {
        var devices = await _devices
            .AsNoTracking()
            .Where(device => EF.Property<Guid>(device, "_ownerId") == ownerId)
            .OrderBy(device => device.CreatedAt)
            .ToListAsync(cancellationToken);

        return await AddAvailability(_mapper.Map<List<DeviceModel>>(devices), cancellationToken);
    }

    public async Task<List<DeviceLookupModel>> SearchDevices(Guid deviceId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var id = new DeviceId(deviceId);
        var devices = await _devices
            .AsNoTracking()
            .Where(device => device.Id == id)
            .OrderBy(device => device.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var available = await AddAvailability(_mapper.Map<List<DeviceModel>>(devices), cancellationToken);
        return available.Select(device => new DeviceLookupModel(device.Id, device.Name, device.Status)).ToList();
    }

    public async Task<DeviceAccessModel?> GetDeviceAccess(Guid deviceId, Guid userId, CancellationToken cancellationToken)
    {
        var id = new DeviceId(deviceId);
        var device = await _devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        return device is null ? null : new DeviceAccessModel(device.OwnerId.Value == userId, device.Name,
            device.Status == DeviceStatus.Online, device.StatusVersion, device.AgentVersion, device.IsAgentEnabled);
    }

    public async Task<DeviceAgentModel?> GetDeviceAgent(Guid deviceId, Guid userId, CancellationToken cancellationToken)
    {
        var id = new DeviceId(deviceId);
        var agent = await _devices.AsNoTracking()
            .Where(device => device.Id == id && EF.Property<Guid>(device, "_ownerId") == userId)
            .Select(device => new { device.Id, device.RegistrationId, device.AgentVersion, Enabled = device.AgentKeyHash != null })
            .SingleOrDefaultAsync(cancellationToken);
        return agent is null ? null : new DeviceAgentModel(agent.Id.Value, agent.RegistrationId, agent.AgentVersion, agent.Enabled);
    }

    private async Task<List<DeviceModel>> AddAvailability(List<DeviceModel> devices, CancellationToken cancellationToken)
    {
        if (devices.Count == 0) return devices;
        var availability = await _availability.GetAvailability(devices.Select(device => device.Id).ToArray(), cancellationToken);
        foreach (var device in devices)
        {
            device.Status = (device.Status, availability[device.Id]) switch
            {
                (DeviceStatus.Offline, _) => DeviceStatus.Offline,
                (_, DeviceStatus.Busy) => DeviceStatus.Busy,
                (DeviceStatus.Online, DeviceStatus.Online) => DeviceStatus.Online,
                _ => DeviceStatus.Offline
            };
        }
        return devices;
    }
}
