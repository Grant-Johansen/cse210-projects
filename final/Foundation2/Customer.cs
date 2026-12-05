class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address; 
    }
    public bool CustomerLivesInUSA(Address address, string country)
    {
        if (address.InUSA(country) == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}