class Cycling : Activity
{
    private double _speed;
    public Cycling ( double time, double speed) : base (time)
    {
        _speed = speed;
    }
    public double CalDistance()
    {
        return Math.Round((_speed/60.0)*GetTime(),3);
    }
    public double CalPace()
    {
        return Math.Round(60.0/_speed,3);
    }


    public override string GetSummary()
    {
        return $"Cycling ({GetTime()} min)- Distance {CalDistance()} miles, Speed {_speed} mph, Pace:{CalPace()} min per mile";
    }
}