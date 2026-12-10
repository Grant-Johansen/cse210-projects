class Address 
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;
    private string _postalCode;

    public Address (string street, string city, string state, string country, string postalCode)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
        _postalCode = postalCode; 
    }
    public string FormattedAddress()
    {
        return $"Address: {_street}, {_city} {_state}, {_country} {_postalCode}.";
    }
}