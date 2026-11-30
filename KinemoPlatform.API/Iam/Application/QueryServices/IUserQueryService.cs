using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Queries;

namespace KinemoPlatform.API.Iam.Application.QueryServices;

public interface IUserQueryService
{
    Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> Handle(GetUsersQuery query, CancellationToken cancellationToken = default);
}
