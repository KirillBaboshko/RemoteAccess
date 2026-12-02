using RemoteAccess.Domain.Models.Users;

namespace RemoteAccess.Domain.Services.Token;

public interface ITokenIssuer
{
    Token CreateAccessToken(User user);
    Token CreateConfirmationToken(User user);
}
