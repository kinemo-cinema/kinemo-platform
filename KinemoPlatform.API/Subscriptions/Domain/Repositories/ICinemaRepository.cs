using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;

namespace KinemoPlatform.API.Subscriptions.Domain.Repositories;

public interface ICinemaRepository : IBaseRepository<Cinema>
{
    Task<IEnumerable<Cinema>> GetAllAsync(
        CancellationToken cancellationToken = default);
}