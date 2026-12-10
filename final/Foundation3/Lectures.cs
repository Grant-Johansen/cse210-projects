class Lectures: BaseEvent
{
    private string _speaker;
    private string _capacity;

    public Lectures (string eventTitle, string description, string date, string time, Address address, string speaker, string capacity) : base(eventTitle, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    public override string FullDetails()
    {
        return $"{GetEventTitle()} is an event about {GetDescription()} that will be held on {GetDate()} at {GetTime()} at {GetAddress()}.\nThe speaker will be {_speaker} and {_capacity} people can attend.";
    }
    public override string ShortDetails()
    {
        return $"Leture: {GetEventTitle()} will be held on {GetDate()}";
    }

}