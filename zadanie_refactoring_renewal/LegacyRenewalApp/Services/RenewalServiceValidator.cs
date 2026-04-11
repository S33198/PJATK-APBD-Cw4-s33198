using LegacyRenewalApp.Interfaces;

namespace LegacyRenewalApp.Exceptions.Services;

public class RenewalServiceValidator : IRenewalServiceValidator
{
    public void Validate(int customerId, string planCode, int seatCount, string paymentMethod)
    {
        if (customerId <= 0)
        {
            throw new IdMustBePositiveException();
        }

        if (string.IsNullOrWhiteSpace(planCode))
        {
            throw new PlanCodeIsRequiredException();
        }

        if (seatCount <= 0)
        {
            throw new SeatCountMustBePositive();
        }
        
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            throw new PaymentMethodIsRequiredException();
        }
    }
}