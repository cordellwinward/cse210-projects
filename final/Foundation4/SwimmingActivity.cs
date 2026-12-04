class SwimmingActivity : BaseActivity
{


    public SwimmingActivity(DateOnly date, double activityLenMin)
    : base(date, activityLenMin, "Swimming")
    {
        
    }

    protected override double CalculateDistance()
    {
        throw new NotImplementedException();
    }
}
