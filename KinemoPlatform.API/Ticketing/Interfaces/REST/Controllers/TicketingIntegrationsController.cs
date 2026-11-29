using System.Net.Mime;
using KinemoPlatform.API.Resources;
using KinemoPlatform.API.Ticketing.Application.Services;
using KinemoPlatform.API.Ticketing.Domain.Model.Commands;
using KinemoPlatform.API.Ticketing.Domain.Model.Queries;
using KinemoPlatform.API.Ticketing.Domain.Model.ValueObjects;
using KinemoPlatform.API.Ticketing.Interfaces.REST.Resources;
using KinemoPlatform.API.Ticketing.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Ticketing.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/ticketing-integrations")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Ticketing Integration")]
public class TicketingIntegrationsController(
    ITicketingCommandService commandService,
    ITicketingQueryService queryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Create Integration")]
    [EndpointDescription("Registers a new external ticketing integration.")]
    [ProducesResponseType(typeof(TicketingIntegrationResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateIntegration([FromBody] CreateIntegrationResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateIntegrationCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromTicketingResultAssembler.ToActionResult(result, this, localizer,
            integration => CreatedAtAction(nameof(GetIntegrationById), new { integrationId = integration.Id },
                TicketingIntegrationResourceFromEntityAssembler.ToResourceFromEntity(integration)));
    }

    [HttpGet]
    [EndpointSummary("Get Integrations")]
    [EndpointDescription("Lists ticketing integrations in id order. Optionally filter by cinema.")]
    [ProducesResponseType(typeof(IEnumerable<TicketingIntegrationResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIntegrations([FromQuery] int? cinemaId, CancellationToken cancellationToken)
    {
        var items = await queryService.Handle(new GetIntegrationsQuery(cinemaId), cancellationToken);
        return Ok(items.Select(TicketingIntegrationResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{integrationId:int}")]
    [EndpointSummary("Get Integration by Id")]
    [ProducesResponseType(typeof(TicketingIntegrationResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIntegrationById([FromRoute] int integrationId,
        CancellationToken cancellationToken)
    {
        var integration = await queryService.Handle(new GetIntegrationByIdQuery(integrationId), cancellationToken);
        if (integration is null)
            return Problem(title: localizer["TicketingIntegrationNotFound"].Value,
                statusCode: StatusCodes.Status404NotFound);
        return Ok(TicketingIntegrationResourceFromEntityAssembler.ToResourceFromEntity(integration));
    }

    [HttpPost("{integrationId:int}/syncs")]
    [EndpointSummary("Create Sync")]
    [EndpointDescription("Fetches the latest occupancy of a show from the external provider and records the attempt. The record is returned either way: check its status (Success or Failed) and errorDetails.")]
    [ProducesResponseType(typeof(SyncLogResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateSync([FromRoute] int integrationId,
        [FromBody] SyncOccupancyResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new CreateSyncCommand(integrationId, resource.ShowId), cancellationToken);
        return ActionResultFromTicketingResultAssembler.ToActionResult(result, this, localizer,
            syncLog => CreatedAtAction(nameof(GetSyncById), new { integrationId, syncId = syncLog.Id },
                SyncLogResourceFromEntityAssembler.ToResourceFromEntity(syncLog)));
    }

    [HttpGet("{integrationId:int}/syncs")]
    [EndpointSummary("Get Syncs")]
    [EndpointDescription("Lists the synchronization attempts of an integration, newest first. Optionally filter by show and/or status.")]
    [ProducesResponseType(typeof(IEnumerable<SyncLogResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSyncs([FromRoute] int integrationId, [FromQuery] int? showId,
        [FromQuery] ESyncStatus? status, CancellationToken cancellationToken)
    {
        var syncLogs = await queryService.Handle(new GetSyncLogsQuery(integrationId, showId, status), cancellationToken);
        if (syncLogs is null)
            return Problem(title: localizer["TicketingIntegrationNotFound"].Value,
                statusCode: StatusCodes.Status404NotFound);
        return Ok(syncLogs.Select(SyncLogResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{integrationId:int}/syncs/{syncId:int}")]
    [EndpointSummary("Get Sync by Id")]
    [ProducesResponseType(typeof(SyncLogResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSyncById([FromRoute] int integrationId, [FromRoute] int syncId,
        CancellationToken cancellationToken)
    {
        var syncLog = await queryService.Handle(new GetSyncLogByIdQuery(integrationId, syncId), cancellationToken);
        if (syncLog is null)
            return Problem(title: localizer["TicketingSyncNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(SyncLogResourceFromEntityAssembler.ToResourceFromEntity(syncLog));
    }
}