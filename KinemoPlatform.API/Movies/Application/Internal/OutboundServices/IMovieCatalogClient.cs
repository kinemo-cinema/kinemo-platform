namespace KinemoPlatform.API.Movies.Application.Internal.OutboundServices;

public sealed record MovieCatalogSuggestion(string Title, int? DurationMinutes, string? SourceUrl);

public interface IMovieCatalogClient
{
    Task<IReadOnlyList<MovieCatalogSuggestion>> SearchAsync(string term, CancellationToken cancellationToken);
}
