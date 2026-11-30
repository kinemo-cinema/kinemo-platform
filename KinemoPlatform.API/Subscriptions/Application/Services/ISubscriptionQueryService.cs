using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Domain.Model.Queries;

namespace KinemoPlatform.API.Subscriptions.Application.Services;

public interface ISubscriptionQueryService
{
    Task<IEnumerable<Subscription>> Handle(GetAllSubscriptionsQuery query, CancellationToken cancellationToken = default);

    Task<Subscription?> Handle(
        GetSubscriptionByIdQuery query,
        CancellationToken cancellationToken = default);

    Task<Subscription?> Handle(
        GetSubscriptionByCinemaIdQuery query,
        CancellationToken cancellationToken = default);
    
    Task<IEnumerable<Subscription>> Handle(
        GetSubscriptionsQuery query, 
        CancellationToken cancellationToken = default);
}