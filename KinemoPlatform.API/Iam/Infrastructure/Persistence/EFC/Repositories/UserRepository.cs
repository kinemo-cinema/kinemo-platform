using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Entities;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Npgsql;

namespace KinemoPlatform.API.Iam.Infrastructure.Persistence.EFC.Repositories;

public sealed class UserRepository(AppDbContext context) : BaseRepository<User>(context), IUserRepository
{
    public async Task<bool> ChangePasswordAsync(
        int userId,
        string expectedHash,
        string newHash,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);

        var changed = await Context.Set<User>()
            .Where(user => user.Id == userId &&
                           user.PasswordHash == expectedHash &&
                           user.PasswordSetupHash == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.PasswordHash, newHash)
                .SetProperty(user => user.UpdatedAt, DateTimeOffset.UtcNow),
                cancellationToken);

        if (changed != 1) return false;

        await Context.Set<TokenSession>()
            .Where(session => session.UserId == userId && session.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(session => session.RevokedAt, DateTime.UtcNow),
                cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> CompletePasswordSetupAsync(
        string hash,
        string username,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = User.Normalize(username);

        try
        {
            return await Context.Set<User>()
                .Where(user => user.ManagerSlot == 1 &&
                               user.Role == "Manager" &&
                               user.PasswordSetupHash == hash &&
                               user.PasswordSetupExpiresAt > DateTime.UtcNow)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(user => user.Username, username.Trim())
                    .SetProperty(user => user.NormalizedUsername, normalizedUsername)
                    .SetProperty(user => user.PasswordHash, passwordHash)
                    .SetProperty(user => user.PasswordSetupHash, (string?)null)
                    .SetProperty(user => user.PasswordSetupExpiresAt, (DateTime?)null)
                    .SetProperty(user => user.UpdatedAt, DateTimeOffset.UtcNow),
                    cancellationToken) == 1;
        }
        catch (Exception exception) when (
            exception is MySqlException { Number: 1062 } or
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } ||
            exception.InnerException is MySqlException { Number: 1062 } or
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return false;
        }
    }

    public Task<User?> FindByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        var normalized = User.Normalize(username);

        return Context.Set<User>()
            .SingleOrDefaultAsync(
                user => user.NormalizedUsername == normalized,
                cancellationToken);
    }

    public async Task<bool> TryRegisterAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await AddAsync(user, cancellationToken);

        try
        {
            await Context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is MySqlException { Number: 1062 } or
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            Context.Entry(user).State = EntityState.Detached;
            return false;
        }
    }
}
