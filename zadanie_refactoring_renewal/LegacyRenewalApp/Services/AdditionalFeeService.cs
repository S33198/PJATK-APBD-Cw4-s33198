using System;
using LegacyRenewalApp.Interfaces;

namespace LegacyRenewalApp.Exceptions.Services;

public class AdditionalFeeService : IAdditionalFeeService
{
    public string GetAdditionalFee( 
        string normalizedPaymentMethod, 
        decimal baseAmount, 
        decimal discountAmount,
        bool includePremiumSupport,
        string normalizedPlanCode,
        ref decimal paymentFee)
    {
        decimal supportFee=0m;
        decimal subtotalAfterDiscount = baseAmount - discountAmount;
        string notes= String.Empty;
        if (includePremiumSupport)
        {
            if (normalizedPlanCode == "START")
            {
                supportFee = 250m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            notes += "premium support included; ";
        }
        if (normalizedPaymentMethod == "CARD")
        {
            paymentFee = (subtotalAfterDiscount + supportFee) * 0.02m;
            notes += "card payment fee; ";
        }
        else if (normalizedPaymentMethod == "BANK_TRANSFER")
        {
            paymentFee = (subtotalAfterDiscount + supportFee) * 0.01m;
            notes += "bank transfer fee; ";
        }
        else if (normalizedPaymentMethod == "PAYPAL")
        {
            paymentFee = (subtotalAfterDiscount + supportFee) * 0.035m;
            notes += "paypal fee; ";
        }
        else if (normalizedPaymentMethod == "INVOICE")
        {
            paymentFee = 0m;
            notes += "invoice payment; ";
        }
        else
        {
            throw new ArgumentException("Unsupported payment method");
        }
        return notes;
    }
}