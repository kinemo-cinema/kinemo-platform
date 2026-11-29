namespace KinemoPlatform.API.Subscriptions.Application.Errors;

public enum ESubscriptionError
{
    PlanNotFound,
    SubscriptionNotFound,
    InvalidPayment,
    PaymentProviderUnavailable,
    InvalidPlanChange,
    ActiveSubscriptionAlreadyExists
}
