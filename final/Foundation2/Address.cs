class Address
{
    string _streetAddress;
    string _city;
    string _state;
    string _country;

    public Address(string streetAddress, string city, string state, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
    }

    public string getCountry()
    {
        return _country;
    }

    public string FormatAddress()
    {
        return 
        $"""
        {_streetAddress}
        {_city}, {_state}
        {_country}
        """;
    }

}