using System.Net.Mime;
using KinemoPlatform.API.Maintenance.Application.Services;
using KinemoPlatform.API.Maintenance.Domain.Model.Commands;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;
using KinemoPlatform.API.Maintenance.Interfaces.REST.Resources;
using KinemoPlatform.API.Maintenance.Interfaces.REST.Transform;
using KinemoPlatform.API.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Maintenance.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/incidents")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Incident")]
public class IncidentsController(
    IEquipmentCommandService commandService,
    IEquipmentQueryService queryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Create Incident")]
    [EndpointDescription("Reports a failure on a piece of equipment (US20). A critical incident marks the equipment as faulty.")]
    [ProducesResponseType(typeof(IncidentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentResource resource,
        CancellationToken cancellationToken)
    {
        var command = new CreateIncidentCommand(resource.EquipmentId, resource.Description, resource.Severity);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromEquipmentResultAssembler.ToActionResult(result, this, localizer,
            incident => CreatedAtAction(nameof(GetIncidentById), new { incidentId = incident.Id },
                IncidentResourceFromEntityAssembler.ToResourceFromEntity(incident)));
    }

    [HttpGet]
    [EndpointSummary("Get Incidents")]
    [EndpointDescription("Lists incidents, most urgent first. Optionally filter by equipment, severity and/or status (US24).")]
    [ProducesResponseType(typeof(IEnumerable<IncidentResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetIncidents(
        [FromQuery] int? equipmentId,
        [FromQuery] EIncidentSeverity? severity,
        [FromQuery] EIncidentStatus? status,
        CancellationToken cancellationToken)
    {
        var incidents = await queryService.Handle(new GetIncidentsQuery(equipmentId, severity, status), cancellationToken);
        return Ok(incidents.Select(IncidentResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{incidentId:int}")]
    [EndpointSummary("Get Incident by Id")]
    [ProducesResponseType(typeof(IncidentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIncidentById([FromRoute] int incidentId, CancellationToken cancellationToken)
    {
        var incident = await queryService.Handle(new GetIncidentByIdQuery(incidentId), cancellationToken);
        if (incident is null)
            return Problem(title: localizer["IncidentNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(IncidentResourceFromEntityAssembler.ToResourceFromEntity(incident));
    }
}