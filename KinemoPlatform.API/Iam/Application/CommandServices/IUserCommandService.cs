using KinemoPlatform.API.Iam.Application.Errors;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Shared.Application.Patterns;

namespace KinemoPlatform.API.Iam.Application.CommandServices;

public sealed record AuthenticatedUser(User User, IssuedToken Token);

public interface IUserCommandService
{
    Task<Result<User, EIamError>> Handle(SignUpCommand command, CancellationToken cancellationToken = default);
    Task<Result<bool, EIamError>> Handle(SetManagerPasswordCommand command, CancellationToken cancellationToken = default);
    Task<Result<bool, EIamError>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken = default);
    Task<Result<AuthenticatedUser, EIamError>> Handle(SignInCommand command, CancellationToken cancellationToken = default);
}
