using KinemoPlatform.API.Subscriptions.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Subscriptions.Domain.Model.Queries;

/// <summary>Filtered list of subscriptions. Every filter is optional and filters combine with AND.</summary>
public record GetSubscriptionsQuery(int? CinemaId = null, ESubscriptionStatus? Status = null);