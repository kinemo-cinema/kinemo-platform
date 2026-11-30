using System.Net.Mime;
using KinemoPlatform.API.Execution.Application.Services;
using KinemoPlatform.API.Execution.Domain.Model.Commands;
using KinemoPlatform.API.Execution.Domain.Model.Queries;
using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;
using KinemoPlatform.API.Execution.Interfaces.REST.Resources;
using KinemoPlatform.API.Execution.Interfaces.REST.Transform;
using KinemoPlatform.API.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Execution.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Execution")]
public class ExecutionsController(
    IShowExecutionCommandService commandService,
    IShowExecutionQueryService queryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get All Executions")]
    [EndpointDescription("Lists executions in id order. Optional filters combine with AND: showId, status, and active (in progress or paused; active=false means finished or stopped).")]
    [ProducesResponseType(typeof(IEnumerable<ShowExecutionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? showId,
        [FromQuery] EExecutionStatus? status,
        [FromQuery] bool? active,
        CancellationToken cancellationToken)
    {
        var items = await queryService.Handle(new GetExecutionsQuery(showId, status, active), cancellationToken);
        return Ok(items.Select(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpPost]
    [EndpointSummary("Start Execution")]
    [EndpointDescription("\"Starts the 4D effects of a scheduled show (US13). Requires an unblocked room, no open critical incident in the room's equipment and a movie with sensory tracks. sensoryContentId is deprecated and ignored.\"")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartExecution([FromBody] StartExecutionResource resource,
        CancellationToken cancellationToken)
    {
        var command = StartExecutionCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => CreatedAtAction(nameof(GetExecutionById), new { executionId = e.Id },
                ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }

    [HttpGet("{executionId:int}")]
    [EndpointSummary("Get Execution by Id")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExecutionById([FromRoute] int executionId,
        CancellationToken cancellationToken)
    {
        var execution = await queryService.Handle(new GetExecutionByIdQuery(executionId), cancellationToken);
        if (execution is null)
            return Problem(title: localizer["ExecutionNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(execution));
    }

    [HttpGet("show/{showId:int}")]
    [EndpointSummary("Get Active Execution by Show ID")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Obsolete("Use GET /api/v1/executions?showId=&active=true")]
    public async Task<IActionResult> GetExecutionByShowId([FromRoute] int showId,
        CancellationToken cancellationToken)
    {
        var execution = await queryService.Handle(new GetExecutionByShowIdQuery(showId), cancellationToken);
        if (execution is null) return NotFound();
        return Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(execution));
    }

    [HttpPost("{executionId:int}/pause")]
    [EndpointSummary("Pause Execution")]
    [EndpointDescription("Pause an active execution (US16).")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [Obsolete("Use PATCH /api/v1/executions/{executionId} with status Paused")]
    public async Task<IActionResult> PauseExecution([FromRoute] int executionId,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new PauseExecutionCommand(executionId), cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }

    [HttpPost("{executionId:int}/resume")]
    [EndpointSummary("Resume Execution")]
    [EndpointDescription("Resume a paused execution (US16).")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [Obsolete("Use PATCH /api/v1/executions/{executionId} with status InProgress")]
    public async Task<IActionResult> ResumeExecution([FromRoute] int executionId,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new ResumeExecutionCommand(executionId), cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }

    [HttpPost("{executionId:int}/finish")]
    [EndpointSummary("Finish Execution")]
    [EndpointDescription("Finish an execution normally (US15).")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [Obsolete("Use PATCH /api/v1/executions/{executionId} with status Finished")]
    public async Task<IActionResult> FinishExecution([FromRoute] int executionId,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new FinishExecutionCommand(executionId), cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }

    [HttpPost("{executionId:int}/emergency-stop")]
    [EndpointSummary("Emergency Stop")]
    [EndpointDescription("Trigger an emergency stop (US14).")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [Obsolete("Use POST /api/v1/executions/{executionId}/emergency-events")]
    public async Task<IActionResult> TriggerEmergencyStop([FromRoute] int executionId,
        [FromBody] TriggerEmergencyStopResource resource, CancellationToken cancellationToken)
    {
        var command = TriggerEmergencyStopCommandFromResourceAssembler.ToCommandFromResource(resource, executionId);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }
    
        [HttpPatch("{executionId:int}")]
    [EndpointSummary("Update Execution Status")]
    [EndpointDescription("Pauses (Paused), resumes (InProgress) or finishes (Finished) an execution (US15, US16). Invalid transitions are a 409; emergency stops are created as emergency events.")]
    [ProducesResponseType(typeof(ShowExecutionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateExecutionStatus([FromRoute] int executionId,
        [FromBody] UpdateExecutionStatusResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(
            new ChangeExecutionStatusCommand(executionId, resource.Status), cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            e => Ok(ShowExecutionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }

    // ---- Emergency events ----

    [HttpPost("{executionId:int}/emergency-events")]
    [EndpointSummary("Create Emergency Event")]
    [EndpointDescription("Triggers an emergency stop: stops the effects and records the event (US14). Only in-progress or paused executions can be stopped.")]
    [ProducesResponseType(typeof(EmergencyEventResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateEmergencyEvent([FromRoute] int executionId,
        [FromBody] TriggerEmergencyStopResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(
            new CreateEmergencyEventCommand(executionId, resource.Reason), cancellationToken);
        return ActionResultFromExecutionResultAssembler.ToActionResult(result, this, localizer,
            emergency => CreatedAtAction(nameof(GetEmergencyEventById),
                new { executionId, emergencyEventId = emergency.Id },
                EmergencyEventResourceFromEntityAssembler.ToResourceFromEntity(emergency)));
    }

    [HttpGet("{executionId:int}/emergency-events")]
    [EndpointSummary("List Emergency Events")]
    [ProducesResponseType(typeof(IEnumerable<EmergencyEventResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmergencyEvents([FromRoute] int executionId,
        CancellationToken cancellationToken)
    {
        var execution = await queryService.Handle(new GetExecutionByIdQuery(executionId), cancellationToken);
        if (execution is null)
            return Problem(title: localizer["ExecutionNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(execution.EmergencyEvents.Select(EmergencyEventResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{executionId:int}/emergency-events/{emergencyEventId:int}")]
    [EndpointSummary("Get Emergency Event")]
    [ProducesResponseType(typeof(EmergencyEventResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmergencyEventById([FromRoute] int executionId,
        [FromRoute] int emergencyEventId, CancellationToken cancellationToken)
    {
        var execution = await queryService.Handle(new GetExecutionByIdQuery(executionId), cancellationToken);
        if (execution is null)
            return Problem(title: localizer["ExecutionNotFound"].Value, statusCode: StatusCodes.Status404NotFound);

        var emergency = execution.EmergencyEvents.FirstOrDefault(e => e.Id == emergencyEventId);
        if (emergency is null)
            return Problem(title: localizer["EmergencyEventNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(EmergencyEventResourceFromEntityAssembler.ToResourceFromEntity(emergency));
    }
}