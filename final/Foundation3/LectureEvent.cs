class LectureEvent : Event
{
        private string _speaker;
        private int _capacity;
    public LectureEvent(string eventTitle, string description, DateOnly date, 
                TimeOnly time, Address address, string speaker, int capacity) 
                : base(eventTitle, description, date, time, address, "Lecture")
    {
        _speaker = speaker;
        if (capacity >= 0)
        {
            _capacity = capacity;
        }
    }

    public override string GenerateFullDetails()
    {
        return 
        $"""
        {GenerateStandardDetails()}
        Event Type: {getEventType()}
        Speaker Name: {_speaker}
        Capacity: {_capacity}
        """;
    }
}