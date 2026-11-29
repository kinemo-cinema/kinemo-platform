using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Iam.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
    /// <summary>Atomically registers an account. Returns false for a competing registration of the same username.</summary>
    Task<bool> TryRegisterAsync(User user, CancellationToken cancellationToken = default);
}
