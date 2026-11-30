namespace KinemoPlatform.API.Subscriptions.Domain.Model.Commands;

public record CreatePlanChangeCommand(int SubscriptionId, int NewPlanId);