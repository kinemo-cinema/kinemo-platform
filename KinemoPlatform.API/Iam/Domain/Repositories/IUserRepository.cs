using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Iam.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    Task<bool> TryRegisterAsync(
        User user,
        CancellationToken cancellationToken = default);

    Task<bool> CompletePasswordSetupAsync(
        string hash,
        string username,
        string passwordHash,
        CancellationToken cancellationToken = default);

    Task<bool> ChangePasswordAsync(
        int userId,
        string expectedHash,
        string newHash,
        CancellationToken cancellationToken = default);
}