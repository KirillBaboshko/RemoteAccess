using MediatR;
using RemoteAccess.Application.Features.Auth.Models;

namespace RemoteAccess.Application.Features.Auth.Commands;

public class LoginUserCommand : IRequest<LoginResult>
{
    public AuthDataInfo DataInfo { get; init; }
    public LoginUserCommand(AuthDataInfo dataInfo)
    {
        DataInfo = dataInfo;
    }
}
