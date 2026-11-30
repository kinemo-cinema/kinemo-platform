using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Transform;
public static class SignInCommandFromResourceAssembler
{
    public static SignInCommand ToCommandFromResource(SignInResource resource) => new(resource.Username, resource.Password);
}
