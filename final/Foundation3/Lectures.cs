class Lectures: BaseEvent
{
    private string _speaker;
    private string _capacity;

    public Lectures (string eventTitle, string description, string date, string time, Address address, string speaker, string capacity) : base(eventTitle, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    // public string FormattedEvent()
    // {
    //     return $"{}";
    // }
    

}