using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Npgsql;

namespace KinemoPlatform.API.Iam.Infrastructure.Persistence.EFC.Repositories;

public sealed class UserRepository(AppDbContext context) : BaseRepository<User>(context), IUserRepository
{
    public async Task<bool> CompletePasswordSetupAsync(string hash, string passwordHash, CancellationToken cancellationToken = default) =>
        await Context.Set<User>().Where(user => user.NormalizedUsername == "GERENTE@GMAIL.COM" &&
            user.Role == "Manager" && user.PasswordSetupHash == hash && user.PasswordSetupExpiresAt > DateTime.UtcNow)
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.PasswordHash, passwordHash)
                .SetProperty(user => user.PasswordSetupHash, (string?)null)
                .SetProperty(user => user.PasswordSetupExpiresAt, (DateTime?)null)
                .SetProperty(user => user.UpdatedAt, DateTimeOffset.UtcNow), cancellationToken) == 1;

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalized = User.Normalize(username);
        return Context.Set<User>().SingleOrDefaultAsync(u => u.NormalizedUsername == normalized, cancellationToken);
    }

    public async Task<bool> TryRegisterAsync(User user, CancellationToken cancellationToken = default)
    {
        await AddAsync(user, cancellationToken);
        try
        {
            await Context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 } or
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            Context.Entry(user).State = EntityState.Detached;
            return false;
        }
    }
}
