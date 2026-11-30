namespace KinemoPlatform.API.Movies.Interfaces.ACL;

public record MovieInfo(int MovieId, bool IsActive);
public record SensoryContentInfo(int SensoryContentId, int TrackCount);

/// <summary>Facade that exposes Movies data to other bounded contexts.</summary>
public interface IMoviesContextFacade
{
    /// <summary>Basic info of a movie, or null when it does not exist.</summary>
    Task<MovieInfo?> FetchMovieInfo(int movieId, CancellationToken cancellationToken = default);
    
    /// <summary>The sensory content of a movie, or null when the movie does not exist.</summary>
    Task<SensoryContentInfo?> FetchSensoryContentInfo(int movieId, CancellationToken cancellationToken = default);
}