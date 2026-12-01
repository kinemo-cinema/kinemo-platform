using System.Text;
using System.Security.Cryptography;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.Errors;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Shared.Application.Patterns;

namespace KinemoPlatform.API.Iam.Application.Internal.CommandServices;

public sealed class UserCommandService(
    IUserRepository users,
    IHashingService hashing,
    ITokenService tokens) : IUserCommandService
{
    public async Task<Result<bool, EIamError>> Handle(
        ChangePasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.NewPassword.Length < 10 ||
            Encoding.UTF8.GetByteCount(command.NewPassword) > 72)
            return new Result<bool, EIamError>.Failure(EIamError.InvalidPassword);

        var user = await users.FindByIdAsync(command.UserId, cancellationToken);

        if (Encoding.UTF8.GetByteCount(command.CurrentPassword) > 72 ||
            user is null ||
            user.PasswordSetupHash is not null ||
            !hashing.Verify(command.CurrentPassword, user.PasswordHash))
            return new Result<bool, EIamError>.Failure(EIamError.IncorrectCurrentPassword);

        if (hashing.Verify(command.NewPassword, user.PasswordHash))
            return new Result<bool, EIamError>.Failure(EIamError.PasswordUnchanged);

        return await users.ChangePasswordAsync(
            user.Id,
            user.PasswordHash,
            hashing.Hash(command.NewPassword),
            cancellationToken)
            ? new Result<bool, EIamError>.Success(true)
            : new Result<bool, EIamError>.Failure(EIamError.IncorrectCurrentPassword);
    }

    public async Task<Result<bool, EIamError>> Handle(
        SetManagerPasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Password.Length < 10 ||
            Encoding.UTF8.GetByteCount(command.Password) > 72)
            return new Result<bool, EIamError>.Failure(EIamError.InvalidPassword);

        if (command.Code.Length != 64)
            return new Result<bool, EIamError>.Failure(EIamError.InvalidSetupCode);

        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(command.Code)));

        return await users.CompletePasswordSetupAsync(
            hash,
            command.Username,
            hashing.Hash(command.Password),
            cancellationToken)
            ? new Result<bool, EIamError>.Success(true)
            : new Result<bool, EIamError>.Failure(EIamError.InvalidSetupCode);
    }

    public async Task<Result<User, EIamError>> Handle(
        SignUpCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Password.Length < 10 ||
            Encoding.UTF8.GetByteCount(command.Password) > 72)
            return new Result<User, EIamError>.Failure(EIamError.InvalidPassword);

        if (User.Normalize(command.Username) == "GERENTE@GMAIL.COM" ||
            await users.FindByUsernameAsync(command.Username, cancellationToken) is not null)
            return new Result<User, EIamError>.Failure(EIamError.UsernameTaken);

        var user = new User(
            command.Username,
            hashing.Hash(command.Password));

        return await users.TryRegisterAsync(user, cancellationToken)
            ? new Result<User, EIamError>.Success(user)
            : new Result<User, EIamError>.Failure(EIamError.UsernameTaken);
    }

    public async Task<Result<AuthenticatedUser, EIamError>> Handle(
        SignInCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await users.FindByUsernameAsync(
            command.Username,
            cancellationToken);

        if (Encoding.UTF8.GetByteCount(command.Password) > 72 ||
            user?.PasswordSetupHash is not null ||
            !hashing.Verify(command.Password, user?.PasswordHash) ||
            user is null)
            return new Result<AuthenticatedUser, EIamError>.Failure(
                EIamError.InvalidCredentials);

        var token = await tokens.IssueAsync(user, cancellationToken);

        return new Result<AuthenticatedUser, EIamError>.Success(
            new AuthenticatedUser(user, token));
    }
}
