abstract class Activity
{
    private double _time;
    public Activity(double time)
    {
        _time = time;
    }

    public abstract string GetSummary();
    public double GetTime()
    {
        return _time;
    }
}
