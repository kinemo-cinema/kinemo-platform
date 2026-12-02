using KinemoPlatform.API.Movies.Application.Errors;
using KinemoPlatform.API.Movies.Domain.Model.Aggregates;
using KinemoPlatform.API.Movies.Domain.Model.Commands;
using KinemoPlatform.API.Shared.Application.Patterns;

namespace KinemoPlatform.API.Movies.Application.Services;

public interface IMovieCommandService
{
    Task<Result<Movie, EMovieError>> Handle(
        CreateMovieCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        UpdateMovieCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        DeactivateMovieCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        ActivateMovieCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        AssociateSensoryFileCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        ConfigureEffectsProfileCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Movie, EMovieError>> Handle(
        UploadSensoryTrackCommand command,
        CancellationToken cancellationToken = default);
}