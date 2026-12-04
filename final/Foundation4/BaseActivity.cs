abstract class BaseActivity
{
    private DateOnly _date;
    private double _activityLengthMin;
    private string _activity;

    public BaseActivity(DateOnly date, double activityLenMin, string activity)
    {
        _date = date;
        _activityLengthMin = activityLenMin;
        _activity = activity;
    }

    protected double GetActivityLengthMin()
    {
        return _activityLengthMin;
    }

    protected abstract double CalculateDistance();

    protected virtual double CalculateSpeed()
    {
        return CalculateDistance() / _activityLengthMin * 60;
    }

    private double CalculatePace()
    {
        return _activityLengthMin / CalculateDistance();
    }

    public string CreateSummary()
    {
        return 
        $" {_date.ToString("dd MMM yyyy")} {_activity} ({_activityLengthMin} min)- Distance: {CalculateDistance():F2} km, Speed: {CalculateSpeed():F2} kph, Pace: {CalculatePace():F2} min per km";
    }
}