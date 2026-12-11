class Swimming : Activity
{
    private double _numOfLaps;
    public Swimming ( double time, double numOfLaps) : base (time)
    {
        _numOfLaps = numOfLaps;
    }
    public double CalDistance()
    {
        return Math.Round(_numOfLaps*50.0/1000.0*0.62,3);
    }
    public double CalSpeed()
    {
        return Math.Round((CalDistance()/GetTime())*60.0,3);
    }
     public double CalPace() //This equation feels weird but is correct. It is measuring in min per mile
    {
        return Math.Round(GetTime()/CalDistance(),3);
    }


    public override string GetSummary()
    {
        return $"Swimming ({GetTime()} min)- Distance {CalDistance()} miles, Speed {CalSpeed()} mph, Pace:{CalPace()} min per mile\nYou totaled {_numOfLaps} laps.";
    }
}