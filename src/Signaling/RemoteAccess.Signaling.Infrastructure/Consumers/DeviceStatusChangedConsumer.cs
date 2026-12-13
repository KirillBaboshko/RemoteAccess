using MassTransit;
using MediatR;
using RemoteAccess.Contracts.Core.Devices;
using RemoteAccess.Signaling.Application.Features.Devices.Commands;

namespace RemoteAccess.Signaling.Infrastructure.Consumers;

public sealed class DeviceStatusChangedConsumer(ISender sender) : IConsumer<DeviceStatusChanged>
{
    public Task Consume(ConsumeContext<DeviceStatusChanged> context)
    {
        var message = context.Message;
        return sender.Send(new ApplyDeviceStatusChangedCommand(message.EventId, message.DeviceId,
            message.StatusVersion, message.IsOnline, message.AgentVersion, message.IsAgentEnabled), context.CancellationToken);
    }
}
