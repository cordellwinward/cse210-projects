using System;

class Program
{
    static void Main(string[] args)
    {
        Address address = new Address("123 state st", "Rexburg", "ID", "USA");

        Customer customer1 = new Customer("Jake Smith", address);
        Customer customer2 = new Customer("Emma Rigby", "16-16 7th Ave", "Vancouver", "British Columbia", "Canada");
        
        List<Product> order1Products = [
            new Product("Shirt", 5234, 14.99m, 3),
            new Product("Pants", 6541, 24.95m, 2),
            new Product("Earbuds", 9514, 42.37m, 1),
        ];

        List<Order> orders = [
            new Order(customer1, order1Products),
            new Order(customer2)
            ];

        Product pot = new Product("Pot", 5616, 29.99m, 1);
        Product plate = new Product("Plate", 6515, 3.99m, 16);
        orders[1].AddProduct(pot);
        orders[1].AddProduct(plate);
        orders[1].AddProduct("Bowl", 6518, 2.99m, 8);

        foreach (Order o in orders)
        {
        Console.WriteLine(
            $"""
            PACKING LABEL
            {o.CreatePackingLabel()}
            SHIPPING LABEL
            {o.CreateShippingLabel()}

            ORDER TOTAL PRICE: {o.CalculateOrderTotal()}

            """
        );
        }
    }
}