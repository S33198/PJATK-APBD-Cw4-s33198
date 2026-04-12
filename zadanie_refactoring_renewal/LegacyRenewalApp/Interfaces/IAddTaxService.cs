namespace LegacyRenewalApp.Interfaces;

public interface IAddTaxService
{
    public void AddTax(Customer customer, ref decimal taxRate){}
}