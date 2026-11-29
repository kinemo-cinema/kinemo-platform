using KinemoPlatform.API.Maintenance.Application.Errors;
using KinemoPlatform.API.Resources;
using KinemoPlatform.API.Shared.Application.Patterns;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Maintenance.Interfaces.REST.Transform;

public static class ActionResultFromEquipmentResultAssembler
{
    public static IActionResult ToActionResult<T>(
        Result<T, EEquipmentError> result,
        ControllerBase controller,
        IStringLocalizer<SharedResource> localizer,
        Func<T, IActionResult> onSuccess)
    {
        return result switch
        {
            Result<T, EEquipmentError>.Success success => onSuccess(success.Value),
            Result<T, EEquipmentError>.Failure failure => failure.Error switch
            {
                EEquipmentError.EquipmentNotFound => controller.Problem(
                    title: localizer["EquipmentNotFound"].Value,
                    statusCode: StatusCodes.Status404NotFound),
                EEquipmentError.DuplicateEquipment => controller.Problem(
                    title: localizer["EquipmentNameDuplicated"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                _ => controller.Problem(
                    title: localizer["UnexpectedServerError"].Value,
                    statusCode: StatusCodes.Status500InternalServerError)
            },
            _ => controller.Problem(
                title: localizer["UnexpectedServerError"].Value,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}