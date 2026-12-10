class BaseEvent
{
    private string _eventTitle;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public BaseEvent (string eventTitle, string description, string date, string time, Address address)
    {
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;

    }
    public string GetEventTitle()
    {
        return _eventTitle;
    }
    public string GetDescription()
    {
        return _description;
    }
    public string GetDate()
    {
        return _date;
    }
    public string GetTime()
    {
        return _time;
    }
    public Address GetAddress()
    {
        return _address;
    }
    public string StandardDetails()
    {
        return $"{_eventTitle}, Description: {_description} that will be held on {_date} at {_time} at {_address.FormattedAddress()}";
    }
    public virtual string FullDetails()
    {
        return $"{_eventTitle} is a {_description} that will be held on {_date} at {_time} at {_address.FormattedAddress()}.";
    }
    public virtual string ShortDetails()
    {
        return $"{_eventTitle} will be held on {_date}";
    }
    
    
}