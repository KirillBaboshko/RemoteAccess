using MassTransit;
using RemoteAccess.Contracts.Core.Devices;
using RemoteAccess.Domain.Services.Devices;
using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Infrastructure.Clients;

public sealed class DeviceStatusPublisher(ISendEndpointProvider endpoints) : IDeviceStatusPublisher
{
    public async Task PublishStatusChanged(Device device, CancellationToken cancellationToken)
    {
        var endpoint = await endpoints.GetSendEndpoint(new Uri("queue:" + DeviceStatusQueues.Changed));
        var message = new DeviceStatusChanged(Guid.NewGuid(), device.Id.Value, device.StatusVersion,
            device.Status == DeviceStatus.Online, device.AgentVersion, device.IsAgentEnabled);
        await endpoint.Send(message, context => context.MessageId = message.EventId, cancellationToken);
    }
}
