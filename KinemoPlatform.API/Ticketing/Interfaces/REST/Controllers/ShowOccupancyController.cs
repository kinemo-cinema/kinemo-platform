using System.Net.Mime;
using KinemoPlatform.API.Resources;
using KinemoPlatform.API.Ticketing.Application.Services;
using KinemoPlatform.API.Ticketing.Domain.Model.Queries;
using KinemoPlatform.API.Ticketing.Interfaces.REST.Resources;
using KinemoPlatform.API.Ticketing.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Ticketing.Interfaces.REST.Controllers;

/// <summary>The synchronized occupancy of a show. A show has at most one, so it is a singleton sub-resource.</summary>
[ApiController]
[Route("api/v1/shows/{showId:int}/occupancy")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Ticketing Integration")]
public class ShowOccupancyController(
    ITicketingQueryService queryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get Show Occupancy")]
    [EndpointDescription("Returns the last occupancy synchronized from the ticketing provider for the show.")]
    [ProducesResponseType(typeof(ShowOccupancyResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOccupancy([FromRoute] int showId, CancellationToken cancellationToken)
    {
        var occupancy = await queryService.Handle(new GetOccupancyByShowIdQuery(showId), cancellationToken);
        if (occupancy is null)
            return Problem(title: localizer["ShowOccupancyNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(ShowOccupancyResourceFromEntityAssembler.ToResourceFromEntity(occupancy));
    }
}