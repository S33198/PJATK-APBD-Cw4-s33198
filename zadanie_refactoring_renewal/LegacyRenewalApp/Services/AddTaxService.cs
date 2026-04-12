using LegacyRenewalApp.Interfaces;

namespace LegacyRenewalApp.Exceptions.Services;

public class AddTaxService :  IAddTaxService
{
    public void AddTax(Customer customer, ref decimal taxRate)
    {
        if (customer.Country == "Poland")
        {
            taxRate = 0.23m;
        }
        else if (customer.Country == "Germany")
        {
            taxRate = 0.19m;
        }
        else if (customer.Country == "Czech Republic")
        {
            taxRate = 0.21m;
        }
        else if (customer.Country == "Norway")
        {
            taxRate = 0.25m;
        }
        
    }
}