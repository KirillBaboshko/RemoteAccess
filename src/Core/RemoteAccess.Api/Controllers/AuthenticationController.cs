using System.IdentityModel.Tokens.Jwt;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RemoteAccess.Application.Features.Users.Commands;
using RemoteAccess.Application.Features.Users.Models;
using RemoteAccess.Common.Extensions;
using RemoteAccess.Common.Security;

namespace RemoteAccess.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthenticationController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(EmailConfirmationRequired), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Register(AuthDataInfo dataInfo, CancellationToken cancellationToken) =>
        Accepted(await sender.Send(new RegisterUserCommand(dataInfo), cancellationToken));

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(EmailConfirmationRequired), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(AuthDataInfo dataInfo, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginUserCommand(dataInfo), cancellationToken);
        return result is EmailConfirmationRequired pending ? Accepted(pending) : Ok(result);
    }

    [HttpPost("email/confirm")]
    [Authorize(AuthenticationSchemes = EmailAuthentication.ConfirmationScheme)]
    [ProducesResponseType(typeof(AuthResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Confirm(ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ConfirmEmailCommand(User.GetUserId(), User.FindFirst("sub")!.Value,
            Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Jti)!.Value), request.Code), cancellationToken);
        return result is null ? NoContent() : Ok(result);
    }

    [HttpPost("email/resend")]
    [Authorize(AuthenticationSchemes = EmailAuthentication.ConfirmationScheme)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Resend(CancellationToken cancellationToken)
    {
        await sender.Send(new ResendEmailCodeCommand(User.GetUserId(), User.FindFirst("sub")!.Value), cancellationToken);
        return Accepted();
    }
}
