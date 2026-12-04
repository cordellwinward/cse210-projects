class LectureEvent : Event
{
    private int _capacity;
    public LectureEvent(string eventTitle, string description, DateOnly date, TimeOnly time, string address, int capacity) 
    : base(eventTitle, description, date, time, address, "Lecture")
    {
        if (capacity >= 0)
        {
            _capacity = capacity;
        }
    }
}