class ReceptionEvent : Event
{
    private string _rsvpEmail;
    public ReceptionEvent(string eventTitle, string description, DateOnly date, 
            TimeOnly time, Address address, string rsvpEmail) 
            : base(eventTitle, description, date, time, address, "Reception")
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GenerateFullDetails()
    {
        return 
        $"""
        {GenerateStandardDetails()}
        Event Type: {getEventType()}
        RSVP Email: {_rsvpEmail}
        """;
    }
}