namespace LegacyRenewalApp.Interfaces;

public interface IAddDiscountService
{
    public string AddDiscount(Customer customer, 
        ref decimal discountAmount, 
        decimal baseAmount, 
        SubscriptionPlan plan, 
        int seatCount,
        bool useLoyaltyPoints);
}