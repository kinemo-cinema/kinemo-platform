using KinemoPlatform.API.Execution.Application.Errors;
using KinemoPlatform.API.Resources;
using KinemoPlatform.API.Shared.Application.Patterns;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Execution.Interfaces.REST.Transform;

public static class ActionResultFromExecutionResultAssembler
{
    public static IActionResult ToActionResult<T>(
        Result<T, EExecutionError> result,
        ControllerBase controller,
        IStringLocalizer<SharedResource> localizer,
        Func<T, IActionResult> onSuccess)
    {
        return result switch
        {
            Result<T, EExecutionError>.Success success => onSuccess(success.Value),
            Result<T, EExecutionError>.Failure failure => failure.Error switch
            {
                EExecutionError.ExecutionNotFound => controller.Problem(
                    title: localizer["ExecutionNotFound"].Value,
                    statusCode: StatusCodes.Status404NotFound),
                EExecutionError.ActiveExecutionExists => controller.Problem(
                    title: localizer["ActiveExecutionAlreadyExists"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                EExecutionError.InvalidExecutionState => controller.Problem(
                    title: localizer["InvalidExecutionState"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                EExecutionError.UnsupportedStatusChange => controller.Problem(
                    title: localizer["ExecutionStatusChangeNotSupported"].Value,
                    statusCode: StatusCodes.Status400BadRequest),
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