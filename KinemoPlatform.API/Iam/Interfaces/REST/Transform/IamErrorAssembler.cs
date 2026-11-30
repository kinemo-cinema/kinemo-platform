using KinemoPlatform.API.Iam.Application.Errors;
using KinemoPlatform.API.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Transform;

public static class IamErrorAssembler
{
    public static IActionResult ToActionResult(EIamError error, ControllerBase controller)
    {
        var localizer = controller.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        var status = error switch
        {
            EIamError.UsernameTaken => StatusCodes.Status409Conflict,
            EIamError.InvalidCredentials => StatusCodes.Status401Unauthorized,
            EIamError.UserNotFound => StatusCodes.Status404NotFound,
            EIamError.OwnRoleChange => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
        return controller.Problem(statusCode: status, title: localizer["IamRequestFailed"],
            detail: localizer[$"Iam{error}"]);
    }
}
