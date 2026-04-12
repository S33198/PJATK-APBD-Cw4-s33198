using System;
using LegacyRenewalApp.Exceptions;
using LegacyRenewalApp.Exceptions.Services;
using LegacyRenewalApp.Interfaces;
using LegacyRenewalApp.Models;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly IRenewalServiceValidator _validator;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository; 
        /*public SubscriptionRenewalService(IRenewalServiceValidator validator,
            ICustomerRepository customerRepository,
                ISubscriptionPlanRepository planRepository)
            {
                _customerRepository = customerRepository;
                _subscriptionPlanRepository = planRepository;
                _validator = validator;
        }*/
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
        _validator.Validate(customerId,planCode, seatCount, paymentMethod);
            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            var customer = _customerRepository.GetById(customerId);
            var plan = _subscriptionPlanRepository.GetByCode(normalizedPlanCode);
            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            string notes = string.Empty;
            var discountService = new AddDiscountService();
            var result = discountService.AddDiscount(customer, ref discountAmount,
                baseAmount, 
                plan, 
                seatCount, 
                useLoyaltyPoints);
            decimal supportFee = 0m;
            notes += result;
            decimal paymentFee = 0m;
            var additionalfeeservice = new AdditionalFeeService();
            result = additionalfeeservice.GetAdditionalFee(
                normalizedPaymentMethod,
                baseAmount,
                discountAmount,
                includePremiumSupport,
                normalizedPlanCode,
                ref paymentFee);
            notes += result;
            decimal taxRate = 0.20m;
            var addtaxservice = new AddTaxService();
            addtaxservice.AddTax(customer, ref taxRate);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;
            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }
            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };
            LegacyBillingGateway.SaveInvoice(invoice);
            SendEmail sendemail = new SendEmail();
            sendemail.Send(customer, invoice, normalizedPlanCode);
            return invoice;
        }
    }
}
