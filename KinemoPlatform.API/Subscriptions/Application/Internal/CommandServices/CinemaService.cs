using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Subscriptions.Application.Services;
using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Domain.Repositories;

namespace KinemoPlatform.API.Subscriptions.Application.Internal.CommandServices;

public class CinemaService(
    ICinemaRepository cinemaRepository,
    IUnitOfWork unitOfWork) : ICinemaService
{
    public Task<IEnumerable<Cinema>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return cinemaRepository.GetAllAsync(cancellationToken);
    }

    public Task<Cinema?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return cinemaRepository.FindByIdAsync(id, cancellationToken);
    }

    public async Task<Cinema> CreateAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var cinema = new Cinema(name);

        await cinemaRepository.AddAsync(cinema, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return cinema;
    }

    public async Task<Cinema?> RenameAsync(
        int id,
        string name,
        CancellationToken cancellationToken = default)
    {
        var cinema = await cinemaRepository.FindByIdAsync(
            id, cancellationToken);

        if (cinema is null)
            return null;

        cinema.Rename(name);

        cinemaRepository.Update(cinema);

        await unitOfWork.CompleteAsync(cancellationToken);

        return cinema;
    }
}