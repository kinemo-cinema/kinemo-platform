using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;

namespace KinemoPlatform.API.Subscriptions.Application.Services;

public interface ICinemaService
{
    Task<IEnumerable<Cinema>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Cinema?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Cinema> CreateAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task<Cinema?> RenameAsync(
        int id,
        string name,
        CancellationToken cancellationToken = default);
}