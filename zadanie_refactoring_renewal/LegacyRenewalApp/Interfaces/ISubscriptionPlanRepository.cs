namespace LegacyRenewalApp.Interfaces;

public interface ISubscriptionPlanRepository
{
    SubscriptionPlan GetByCode(string Code);
}