class ReceptionEvent : Event
{
    private string _rsvpEmail;
    public ReceptionEvent(string eventTitle, string description, DateOnly date, TimeOnly time, string address, string rsvpEmail) 
    : base(eventTitle, description, date, time, address, "Reception")
    {
        _rsvpEmail = rsvpEmail;
    }
}