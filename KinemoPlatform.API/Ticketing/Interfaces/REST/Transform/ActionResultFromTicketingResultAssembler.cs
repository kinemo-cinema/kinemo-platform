using KinemoPlatform.API.Resources;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Ticketing.Application.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Ticketing.Interfaces.REST.Transform;

public static class ActionResultFromTicketingResultAssembler
{
    public static IActionResult ToActionResult<T>(
        Result<T, ETicketingError> result,
        ControllerBase controller,
        IStringLocalizer<SharedResource> localizer,
        Func<T, IActionResult> onSuccess)
    {
        return result switch
        {
            Result<T, ETicketingError>.Success success => onSuccess(success.Value),
            Result<T, ETicketingError>.Failure failure => failure.Error switch
            {
                ETicketingError.IntegrationNotFound => controller.Problem(
                    title: localizer["TicketingIntegrationNotFound"].Value,
                    statusCode: StatusCodes.Status404NotFound),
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