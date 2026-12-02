using RemoteAccess.Data.DataProviders.Users.Model;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Users.Models;

public sealed record AuthResult(UserShortModel User, Token Token) : LoginResult;
