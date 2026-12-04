using System;

class Program
{
    static void Main(string[] args)
    {
        Address myAddress = new Address("123 state st", "Rexburg", "ID", "USA");
        Address myAddress2 = new Address("16-16 7th ave", "Vancouver", "British Columbia", "Canada");

        // Console.WriteLine(myAddress.getCountry());
        // Console.WriteLine(myAddress2.getCountry());

        // Product myProduct = new Product("Shirt", 5234, 19.99m, 3);
        // Console.WriteLine(
        //     $"""
        //     {myProduct.CalculateProductTotalCost()}
        //     {myProduct.GetProductID()},
        //     {myProduct.GetProductName()}
        //     """
        // );
        
        Customer myCustomer = new Customer("Jake Smith", myAddress);
        Customer myCustomer2 = new Customer("Emma Rigby", "16-16 7th ave", "Vancouver", "British Columbia", "Canada");
        

        // Console.WriteLine(
        //     $"""
        //     {myCustomer.CustomerInUSA()}
        //     {myCustomer.GetCustomerAddress()}
        //     {myCustomer.GetCustomerName()}
        //     {myCustomer2.CustomerInUSA()}
        //     {myCustomer2.GetCustomerAddress()}
        //     {myCustomer2.GetCustomerName()}
        //     """
        // );
    }
}