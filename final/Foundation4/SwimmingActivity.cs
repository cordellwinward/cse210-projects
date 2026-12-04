class SwimmingActivity : BaseActivity
{
    private double _numOfLaps;
    public SwimmingActivity(DateOnly date, double activityLenMin, int numOfLaps)
    : base(date, activityLenMin, "Swimming")
    {
        if (numOfLaps > 0)
        {
            _numOfLaps = numOfLaps;
        }
        else
        {
            throw new ArgumentException("numOfLaps must be greater than 0");
        }
    }

    protected override double CalculateDistance()
    {
        return _numOfLaps * 50 / 1000;
    }
}
