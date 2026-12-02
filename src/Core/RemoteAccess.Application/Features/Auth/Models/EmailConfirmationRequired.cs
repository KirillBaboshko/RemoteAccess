using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Application.Features.Users.Models;

public abstract record LoginResult;

public sealed record EmailConfirmationRequired(Token ConfirmationToken, bool CodeRequested) : LoginResult;
