class Order
{
    private Customer _customer;
    private List<Product> _products;

    public Order(Customer customer, List<Product> products)
    {
        _customer = customer;
        _products = products;
    }

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public void AddProduct(string name, int id, decimal unitPrice, int quantity)
    {
        _products.Add(new Product(name, id, unitPrice, quantity));
    }

    public string CreateShippingLabel()
    {
        return 
        $"""
        {_customer.GetCustomerName()}
        {_customer.GetCustomerAddress()}
        """;
    }

    public string CreatePackingLabel()
    {
        string packingLabel = 
        """
        Products
        
        """;
        foreach (Product p in _products)
        {
            packingLabel += 
            $"""
            Product ID: {p.GetProductID()}, Name: {p.GetProductName()}, Quantity: {p.GetQuantity()}

            """;
        }
        return packingLabel;
    }

    private int CalculateShippingCost()
    {
        if (_customer.CustomerInUSA())
        {
            return 5;
        }
        else
        {
            return 35;
        }
    }

    public decimal CalculateOrderTotal()
    {
        decimal orderTotal = 0.00m;
        foreach (Product p in _products)
        {
            orderTotal += p.CalculateProductTotalCost();
        }
        orderTotal += CalculateShippingCost();
        return orderTotal;
    }
}