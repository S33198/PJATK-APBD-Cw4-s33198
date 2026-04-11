namespace LegacyRenewalApp.Interfaces;

public interface IAddDiscountService
{
    public string AddDiscount(Customer customer, decimal discountAmount, decimal baseAmount);
}