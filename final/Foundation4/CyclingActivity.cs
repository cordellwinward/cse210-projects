class CyclingActivity : BaseActivity
{
    private double _speed;

    public CyclingActivity(DateOnly date, double activityLenMin, double speed)
    : base(date, activityLenMin, "Cycling")
    {
        if (speed >= 0)
        {
            _speed = speed;
        }
        else
        {
            throw new ArgumentException("speed must be greater than 0");
        }
    }

    protected override double CalculateDistance()
    {
        return (_speed * GetActivityLengthMin()) / 60;
    }

    protected override double CalculateSpeed()
    {
        return _speed;
    }
}
