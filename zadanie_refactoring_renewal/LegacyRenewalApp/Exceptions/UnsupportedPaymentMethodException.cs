using System;

namespace LegacyRenewalApp.Exceptions;

public class UnsupportedPaymentMethodException : Exception
{
    public UnsupportedPaymentMethodException() : base("Unsupported payment method") { }
}