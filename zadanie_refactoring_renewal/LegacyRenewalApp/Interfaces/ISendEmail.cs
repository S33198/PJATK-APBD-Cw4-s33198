namespace LegacyRenewalApp.Interfaces;

public interface ISendEmail
{
    public void Send(Customer customer, RenewalInvoice invoice, string normalizedPlanCode) {}
}