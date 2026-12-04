abstract class Event
{
    private string _eventTitle;
    private string _description;
    private DateOnly _date;
    private TimeOnly _time;
    private Address _address;
    private string _eventType;

    public Event(string eventTitle, string description, DateOnly date, TimeOnly time, Address address, string eventType)
    {
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        _eventType = eventType;
    }

    public string GenerateStandardDetails()
    {
        return 
        $"""
        Title: {_eventTitle}
        Description: {_description}
        Date: {_date.ToString("MMM dd, yyyy")}
        Time: {_time.ToShortTimeString()}
        Address: {_address.FormatAddress()}
        """;
    }

    public string GenerateShortDescription()
    {
        return $"Event Type: {_eventType}, Title: {_eventTitle}, Date: {_date.ToString("MMM dd, yyyy")}";
    }

    protected string getEventType()
    {
        return _eventType;
    }

    public abstract string GenerateFullDetails();
}
