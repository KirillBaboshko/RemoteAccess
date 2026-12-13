using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RemoteAccess.Common.Extensions;
using RemoteAccess.Application.Features.Devices.Commands;
using RemoteAccess.Application.Features.Devices.Models;
using RemoteAccess.Application.Features.Devices.Queries;
using RemoteAccess.Data.DataProviders.Devices.Model;
using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class DevicesController: ControllerBase
    {
        private readonly ISender _sender;

        public DevicesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DeviceModel>), StatusCodes.Status200OK)]
        public Task<List<DeviceModel>> GetUserDevices(CancellationToken cancellationToken)
        {
            return _sender.Send(new UserDevicesQuery(User.GetUserId()), cancellationToken);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<DeviceLookupModel>), StatusCodes.Status200OK)]
        public Task<List<DeviceLookupModel>> SearchDevices([FromQuery] string? search, CancellationToken cancellationToken,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            return _sender.Send(new SearchDevicesQuery(User.GetUserId(), search ?? string.Empty, page, pageSize), cancellationToken);
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(DeviceRegistrationResult), StatusCodes.Status200OK)]
        public Task<DeviceRegistrationResult> RegisterDevice([FromBody] DeviceInfo deviceInfo, CancellationToken cancellationToken)
        {
            return _sender.Send(new AppendDeviceCommand(deviceInfo, User.GetUserId()), cancellationToken);
        }

        [HttpPost("toggle-status")]
        [ProducesResponseType(typeof(DeviceStatus), StatusCodes.Status200OK)]
        public Task<DeviceStatus> ToggleStatus([FromBody] DeviceStatusRequest request, CancellationToken cancellationToken)
        {
            return _sender.Send(new ToggleDeviceStatusCommand(request, User.GetUserId()), cancellationToken);
        }

        [HttpPost("{deviceId:guid}/revoke-agent")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> RevokeAgent(Guid deviceId, CancellationToken cancellationToken)
        {
            await _sender.Send(new RevokeDeviceAgentCommand(deviceId, User.GetUserId()), cancellationToken);
            return NoContent();
        }

    }

}
