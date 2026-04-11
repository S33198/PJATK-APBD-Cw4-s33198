using System;

namespace LegacyRenewalApp.Exceptions;

public class PaymentMethodIsRequiredException : Exception
{
    public PaymentMethodIsRequiredException() : base("Payment method is required") {}
}