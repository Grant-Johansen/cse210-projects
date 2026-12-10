class Reception: BaseEvent
{
    private string _rsvpEmail;

    public Reception (string eventTitle, string description, string date, string time, Address address, string rsvpEmail) : base(eventTitle, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }
    public override string FullDetails()
    {
        return $"{GetEventTitle()} is an event about {GetDescription()} that will be held on {GetDate()} at {GetTime()} at {GetAddress()}.\nPlease be sure to RSVP at {_rsvpEmail}";
    }
    public override string ShortDetails()
    {
        return $"Reception: {GetEventTitle()} will be held on {GetDate()}";
    }

}