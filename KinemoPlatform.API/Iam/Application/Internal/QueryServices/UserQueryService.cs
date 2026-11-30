using KinemoPlatform.API.Iam.Application.QueryServices;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Queries;
using KinemoPlatform.API.Iam.Domain.Repositories;

namespace KinemoPlatform.API.Iam.Application.Internal.QueryServices;

public sealed class UserQueryService(IUserRepository users) : IUserQueryService
{
    public Task<IEnumerable<User>> Handle(GetUsersQuery query, CancellationToken cancellationToken = default) =>
        users.ListAsNoTrackingAsync(cancellationToken);

    public Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default) =>
        users.FindByIdAsNoTrackingAsync(query.UserId, cancellationToken);
}
