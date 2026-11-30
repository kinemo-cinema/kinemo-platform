using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Transform;
public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource) => new(resource.Username, resource.Password);
}
