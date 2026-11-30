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
                EExecutionError.ShowNotFound => controller.Problem(
                    title: localizer["ExecutionShowNotFound"].Value,
                    statusCode: StatusCodes.Status404NotFound),
                EExecutionError.ShowNotScheduled => controller.Problem(
                    title: localizer["ExecutionShowNotScheduled"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                EExecutionError.RoomNotReady => controller.Problem(
                    title: localizer["ExecutionRoomNotReady"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                EExecutionError.CriticalFailureDetected => controller.Problem(
                    title: localizer["ExecutionCriticalFailureDetected"].Value,
                    statusCode: StatusCodes.Status409Conflict),
                EExecutionError.SensoryContentNotReady => controller.Problem(
                    title: localizer["ExecutionSensoryContentNotReady"].Value,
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