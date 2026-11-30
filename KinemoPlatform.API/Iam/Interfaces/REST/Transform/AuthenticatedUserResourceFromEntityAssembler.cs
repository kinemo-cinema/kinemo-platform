using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Transform;
public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(AuthenticatedUser authenticated) =>
        new(authenticated.User.Id, authenticated.User.Username,
            authenticated.Token.Token, authenticated.Token.ExpiresAt, authenticated.User.Role);
}
