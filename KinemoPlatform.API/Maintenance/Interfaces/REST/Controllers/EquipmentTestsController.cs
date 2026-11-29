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
[Route("api/v1/equipment-tests")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Equipment Test")]
public class EquipmentTestsController(
    IEquipmentCommandService commandService,
    IEquipmentQueryService queryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Create Equipment Test")]
    [EndpointDescription("Runs a diagnostic test on one effect channel of a piece of equipment (US17).")]
    [ProducesResponseType(typeof(EquipmentTestResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateEquipmentTest([FromBody] CreateEquipmentTestResource resource,
        CancellationToken cancellationToken)
    {
        var command = new CreateEquipmentTestCommand(resource.EquipmentId, resource.Channel);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromEquipmentResultAssembler.ToActionResult(result, this, localizer,
            test => CreatedAtAction(nameof(GetEquipmentTestById), new { testId = test.Id },
                EquipmentTestResourceFromEntityAssembler.ToResourceFromEntity(test)));
    }

    [HttpGet]
    [EndpointSummary("Get Equipment Tests")]
    [EndpointDescription("Lists equipment tests, newest first. Optionally filter by equipment and/or result.")]
    [ProducesResponseType(typeof(IEnumerable<EquipmentTestResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetEquipmentTests(
        [FromQuery] int? equipmentId,
        [FromQuery] ETestResult? result,
        CancellationToken cancellationToken)
    {
        var tests = await queryService.Handle(new GetEquipmentTestsQuery(equipmentId, result), cancellationToken);
        return Ok(tests.Select(EquipmentTestResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{testId:int}")]
    [EndpointSummary("Get Equipment Test by Id")]
    [ProducesResponseType(typeof(EquipmentTestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEquipmentTestById([FromRoute] int testId, CancellationToken cancellationToken)
    {
        var test = await queryService.Handle(new GetEquipmentTestByIdQuery(testId), cancellationToken);
        if (test is null)
            return Problem(title: localizer["EquipmentTestNotFound"].Value, statusCode: StatusCodes.Status404NotFound);
        return Ok(EquipmentTestResourceFromEntityAssembler.ToResourceFromEntity(test));
    }
}