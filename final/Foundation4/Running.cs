class Running : Activity
{
    private double _distance;
    public Running (double distance, double time) : base (time)
    {
        _distance = distance;
    }
    public double CalSpeed()
    {
        return Math.Round((_distance/GetTime())*60.0,3);
    }
    public double CalPace()
    {
        return Math.Round(60.0/CalSpeed(),3);
    }

    public override string GetSummary()
    {
        return $"Running ({GetTime()} min)- Distance {_distance} miles, Speed {CalSpeed()} mph, Pace:{CalPace()} min per mile";
    }
}