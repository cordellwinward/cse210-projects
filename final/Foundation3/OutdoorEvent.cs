class OutdoorEvent : Event
{
    private string _weatherForecast;
    public OutdoorEvent(string eventTitle, string description, DateOnly date, 
                TimeOnly time, Address address, string weatherForecastStatement) 
                : base(eventTitle, description, date, time, address, "Outdoor")
    {
        _weatherForecast = weatherForecastStatement;
    }

    public override string GenerateFullDetails()
    {
        return 
        $"""
        {GenerateStandardDetails()}
        Event Type: {getEventType()}
        Weather Statement: {_weatherForecast}
        """;
    }
}