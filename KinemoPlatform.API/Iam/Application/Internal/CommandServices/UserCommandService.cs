using System.Text;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.Errors;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Iam.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Iam.Application.Internal.CommandServices;
public sealed class UserCommandService(
    IUserRepository users, IHashingService hashing, ITokenService tokens, IUnitOfWork unitOfWork) : IUserCommandService
{
    public async Task<Result<User, EIamError>> Handle(ChangeUserRoleCommand command, CancellationToken cancellationToken = default)
    {
        if (!UserRoles.IsValid(command.Role)) return new Result<User, EIamError>.Failure(EIamError.InvalidRole);
        if (command.UserId == command.ActorId) return new Result<User, EIamError>.Failure(EIamError.OwnRoleChange);
        var user = await users.FindByIdAsync(command.UserId, cancellationToken);
        if (user is null) return new Result<User, EIamError>.Failure(EIamError.UserNotFound);
        user.ChangeRole(command.Role);
        await unitOfWork.CompleteAsync(cancellationToken);
        return new Result<User, EIamError>.Success(user);
    }

    public async Task<Result<User, EIamError>> Handle(
        SignUpCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Password.Length < 10 || Encoding.UTF8.GetByteCount(command.Password) > 72)
            return new Result<User, EIamError>.Failure(EIamError.InvalidPassword);

        if (await users.FindByUsernameAsync(command.Username, cancellationToken) is not null)
            return new Result<User, EIamError>.Failure(EIamError.UsernameTaken);

        var user = new User(command.Username, hashing.Hash(command.Password));
        return await users.TryRegisterAsync(user, cancellationToken)
            ? new Result<User, EIamError>.Success(user)
            : new Result<User, EIamError>.Failure(EIamError.UsernameTaken);
    }

    public async Task<Result<AuthenticatedUser, EIamError>> Handle(
        SignInCommand command, CancellationToken cancellationToken = default)
    {
        var user = await users.FindByUsernameAsync(command.Username, cancellationToken);
        if (Encoding.UTF8.GetByteCount(command.Password) > 72 ||
            !hashing.Verify(command.Password, user?.PasswordHash) || user is null)
            return new Result<AuthenticatedUser, EIamError>.Failure(EIamError.InvalidCredentials);

        var token = await tokens.IssueAsync(user, cancellationToken);
        return new Result<AuthenticatedUser, EIamError>.Success(new AuthenticatedUser(user, token));
    }
}
