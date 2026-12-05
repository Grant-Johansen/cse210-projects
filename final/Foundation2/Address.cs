class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;

    public Address (string city, string state, string street, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }
    public bool InUSA(string country)
    {
        if (country == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public string DisplayAddress()
    {
        return $"Address: {_street} {_city}, {_state} -- {_country}";
    }
    public string GetCountry()
    {
        return _country;
    }
}