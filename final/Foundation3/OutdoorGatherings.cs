class OutdoorGatherings: BaseEvent
{
    private string _weather;

    public OutdoorGatherings (string eventTitle, string description, string date, string time, Address address, string weather) : base(eventTitle, description, date, time, address)
    {
        _weather = weather;
    }
    public override string FullDetails()
    {
        return $"{GetEventTitle()} is an event about {GetDescription()} that will be held on {GetDate()} at {GetTime()} at {GetAddress()}.\nPlease note the weather forcast shows {_weather} for the event. Please dress apporpriately.";
    }
    public override string ShortDetails()
    {
        return $"Reception: {GetEventTitle()} will be held on {GetDate()}";
    }

}