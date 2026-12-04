class Product
{
    private string _name;
    private int _id;
    private decimal _unitPrice;
    private int _quantity;

    public Product(string name, int id, decimal unitPrice, int quantity)
    {
        _name = name;
        _id = id;
        if (unitPrice >= 0)
        {
        _unitPrice = unitPrice;
        }
        else
        {
            throw new ArgumentException("unitPrice cannot be negative");
        }
        if (quantity >= 0)
        {
        _quantity = quantity;
        }
        else
        {
            throw new ArgumentException("quantity cannot be negative");
        }
    }

    public decimal CalculateProductTotalCost()
    {
        return _unitPrice * _quantity;
    }

    public int GetProductID()
    {
        return _id;
    }
    public string GetProductName()
    {
        return _name;
    }

    public int GetQuantity()
    {
        return _quantity;
    }
}