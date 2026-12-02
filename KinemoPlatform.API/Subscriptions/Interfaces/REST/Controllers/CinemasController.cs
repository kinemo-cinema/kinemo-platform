using KinemoPlatform.API.Subscriptions.Application.Services;
using KinemoPlatform.API.Subscriptions.Interfaces.REST.Resources;
using KinemoPlatform.API.Subscriptions.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KinemoPlatform.API.Subscriptions.Interfaces.REST.Controllers;

[ApiController]
[Authorize(Policy = "Manager")]
[Route("api/v1/cinemas")]
[Tags("Cinemas")]
public class CinemasController(
    ICinemaService cinemaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var cinemas = await cinemaService.GetAllAsync(
            cancellationToken);

        return Ok(cinemas.Select(
            CinemaResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{cinemaId:int}")]
    public async Task<IActionResult> GetById(
        int cinemaId,
        CancellationToken cancellationToken)
    {
        var cinema = await cinemaService.GetByIdAsync(
            cinemaId, cancellationToken);

        if (cinema is null)
            return NotFound();

        return Ok(
            CinemaResourceFromEntityAssembler.ToResourceFromEntity(cinema));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCinemaResource resource,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(resource.Name))
            return BadRequest();

        var cinema = await cinemaService.CreateAsync(
            resource.Name, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { cinemaId = cinema.Id },
            CinemaResourceFromEntityAssembler.ToResourceFromEntity(cinema));
    }

    [HttpPatch("{cinemaId:int}")]
    public async Task<IActionResult> Rename(
        int cinemaId,
        CreateCinemaResource resource,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(resource.Name))
            return BadRequest();

        var cinema = await cinemaService.RenameAsync(
            cinemaId, resource.Name, cancellationToken);

        if (cinema is null)
            return NotFound();

        return Ok(
            CinemaResourceFromEntityAssembler.ToResourceFromEntity(cinema));
    }
}