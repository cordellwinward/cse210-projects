class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public Customer(string name, string streetAddress, string city, string state, string country)
    {
        _name = name;
        _address = new Address(streetAddress, city, state, country);
    }

    public bool CustomerInUSA()
    {
        if (_address.getCountry().ToLower() == "usa")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetCustomerAddress()
    {
        return _address.FormatAddress();
    }

    public string GetCustomerName()
    {
        return _name;
    }
}