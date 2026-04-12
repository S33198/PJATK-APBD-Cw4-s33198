namespace LegacyRenewalApp.Interfaces;

public interface IAdditionalFeeService
{
    public string GetAdditionalFee(
        string normalizedPaymentMethod,
        decimal baseAmount,
        decimal discountAmount,
        bool includePremiumSupport,
        string normalizedPlanCode,
        ref decimal paymentFee);
}