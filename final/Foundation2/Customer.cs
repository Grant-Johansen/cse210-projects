class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address; 
    }
    public bool CustomerLivesInUSA( string country)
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
    public string GetAddress()
    {
        return _address.DisplayAddress();
    }
    public string GetName()
    {
        return _name;
    }
}