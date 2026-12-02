using Cortex.Mediator;
using KinemoPlatform.API.Movies.Application.Errors;
using KinemoPlatform.API.Movies.Application.Services;
using KinemoPlatform.API.Movies.Domain.Model.Aggregates;
using KinemoPlatform.API.Movies.Domain.Model.Commands;
using KinemoPlatform.API.Movies.Domain.Model.Events;
using KinemoPlatform.API.Movies.Domain.Repositories;
using KinemoPlatform.API.Movies.Infrastructure.External.FileStorage;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Movies.Application.Internal.CommandServices;

public class MovieCommandService(
    IMovieRepository movieRepository,
    ISensoryFileStorage sensoryFileStorage,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher) : IMovieCommandService
{
    public async Task<Result<Movie, EMovieError>> Handle(
        CreateMovieCommand command,
        CancellationToken cancellationToken = default)
    {
        if (await movieRepository.ExistsByTitleAsync(command.Title, cancellationToken))
            return Fail(EMovieError.DuplicateTitle);

        var movie = new Movie(command);
        await movieRepository.AddAsync(movie, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new MovieCreatedEvent(movie.Id, movie.Title, movie.Genre),
            cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        UpdateMovieCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        var titleChanged = !string.Equals(
            movie.Title, command.Title, StringComparison.OrdinalIgnoreCase);

        if (titleChanged && await movieRepository.ExistsByTitleAsync(command.Title, cancellationToken))
            return Fail(EMovieError.DuplicateTitle);

        movie.UpdateDetails(
            command.Title, command.DurationMinutes, command.Genre);

        movieRepository.Update(movie);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        DeactivateMovieCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdWithSensoryContentAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        movie.Deactivate();
        movieRepository.Update(movie);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new MovieDeactivatedEvent(movie.Id), cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        ActivateMovieCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdWithSensoryContentAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        movie.Activate();
        movieRepository.Update(movie);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        AssociateSensoryFileCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdWithSensoryContentAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        if (!movie.AssociateSensoryFile(
                command.EffectType,
                command.FilePath,
                command.DurationSeconds))
            return Fail(EMovieError.DuplicateEffectType);

        movieRepository.Update(movie);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new SensoryFileAssociatedEvent(
                movie.Id, command.EffectType, command.FilePath),
            cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        ConfigureEffectsProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdWithSensoryContentAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        var previousIntensity = movie.SensoryContent.IntensityLevel;

        movie.ConfigureEffectsProfile(command.IntensityLevel);
        movieRepository.Update(movie);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new SensoryIntensityChangedEvent(
                movie.Id, previousIntensity, command.IntensityLevel),
            cancellationToken);

        return Ok(movie);
    }

    public async Task<Result<Movie, EMovieError>> Handle(
        UploadSensoryTrackCommand command,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.FindByIdWithSensoryContentAsync(
            command.MovieId, cancellationToken);

        if (movie is null)
            return Fail(EMovieError.MovieNotFound);

        if (movie.SensoryContent.Tracks.Any(
                track => track.EffectType == command.EffectType))
            return Fail(EMovieError.DuplicateEffectType);

        var filePath = await sensoryFileStorage.UploadAsync(
            command.Content,
            command.FileName,
            command.MovieId,
            cancellationToken);

        var result = await Handle(
            new AssociateSensoryFileCommand(
                command.MovieId,
                command.EffectType,
                filePath,
                command.DurationSeconds),
            cancellationToken);

        if (result.IsFailure)
            await sensoryFileStorage.DeleteAsync(
                filePath, CancellationToken.None);

        return result;
    }

    private static Result<Movie, EMovieError> Ok(Movie movie) =>
        new Result<Movie, EMovieError>.Success(movie);

    private static Result<Movie, EMovieError> Fail(EMovieError error) =>
        new Result<Movie, EMovieError>.Failure(error);
}