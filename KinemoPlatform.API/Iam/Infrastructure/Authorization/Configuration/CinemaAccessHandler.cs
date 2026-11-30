using KinemoPlatform.API.Iam.Domain.Model.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace KinemoPlatform.API.Iam.Infrastructure.Authorization.Configuration;

public sealed class CinemaAccessRequirement : IAuthorizationRequirement;

public sealed class CinemaAccessHandler : AuthorizationHandler<CinemaAccessRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, CinemaAccessRequirement requirement)
    {
        if (context.User.IsInRole(UserRoles.Manager)) context.Succeed(requirement);
        else if (context.User.IsInRole(UserRoles.Technician) && context.Resource is HttpContext http)
        {
            var action = http.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            var boundedContext = action?.ControllerTypeInfo.Namespace?.Split('.').ElementAtOrDefault(2);
            var read = HttpMethods.IsGet(http.Request.Method);
            var allowed = boundedContext switch
            {
                "Iam" => action?.ActionName is "GetCurrentUser" or "SignOut" or "ChangePassword",
                "Movies" => read || action?.ActionName is "AssociateSensoryFile" or "ConfigureEffectsProfile" or
                    "UpdateSensoryContent" or "CreateSensoryTrack",
                "Scheduling" => read,
                "Rooms" => action?.ActionName != "CreateRoom",
                "Seats" or "Execution" or "Maintenance" => true,
                "Ticketing" => action?.ControllerName == "ShowOccupancy" || action?.ActionName == "GetOccupancyByShowId",
                _ => false
            };
            if (allowed) context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}
