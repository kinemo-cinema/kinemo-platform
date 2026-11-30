using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Transform;
public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity(User user) => new(user.Id, user.Username, user.Role);
}
