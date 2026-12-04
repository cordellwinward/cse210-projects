class CyclingActivity : BaseActivity
{


    public CyclingActivity(DateOnly date, double activityLenMin)
    : base(date, activityLenMin, "Cycling")
    {
        
    }

    protected override double CalculateDistance()
    {
        throw new NotImplementedException();
    }
}
