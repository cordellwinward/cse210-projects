class RunningActivity : BaseActivity
{
    private double _distance;

    public RunningActivity(DateOnly date, double activityLenMin, double distance)
    : base(date, activityLenMin, "Running")
    {
        if (distance > 0)
        {
            _distance = distance;
        }
        else
        {
            throw new ArgumentException("Distance must be greater than 0");
        }
    }

    protected override double CalculateDistance()
    {
        return _distance;
    }
}
