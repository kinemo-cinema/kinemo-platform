using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using KinemoPlatform.API.Movies.Application.Internal.OutboundServices;
using KinemoPlatform.API.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;

namespace KinemoPlatform.API.Movies.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/movie-catalog/suggestions")]
[Tags("Movie")]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("movie-catalog")]
public sealed class MovieCatalogController(
    IMovieCatalogClient client, IMemoryCache cache, IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Find movie metadata in the external catalog")]
    [ProducesResponseType<IReadOnlyList<MovieCatalogSuggestion>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Search(
        [FromQuery, Required, StringLength(100, MinimumLength = 2)] string term,
        CancellationToken cancellationToken)
    {
        if (term.Trim().Length < 2)
        {
            ModelState.AddModelError(nameof(term), localizer["InvalidModelStateTitle"]);
            return ValidationProblem(ModelState);
        }
        var key = "movie-catalog:" + term.Trim().ToUpperInvariant();
        if (cache.TryGetValue(key, out IReadOnlyList<MovieCatalogSuggestion>? cached)) return Ok(cached);
        try
        {
            var results = await client.SearchAsync(term.Trim(), cancellationToken);
            cache.Set(key, results, TimeSpan.FromMinutes(5));
            return Ok(results);
        }
        catch (HttpRequestException) { return Unavailable(); }
        catch (JsonException) { return Unavailable(); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return Unavailable(); }
    }

    private IActionResult Unavailable() => Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
        title: localizer["MovieCatalogUnavailable"]);
}
