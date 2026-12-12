public class Swimming:Activity
{
    string _activityType;
    decimal _numOfLaps;

    public Swimming(int min, decimal numOfLaps):base(min, numOfLaps)
    {
        _activityType = "Swimming";
        _numOfLaps = numOfLaps;
        
    }
    public override decimal GetDistance()
    {
        return _numOfLaps * 50 / 1000 * 0.62m;
    }
    public override string GetSummary()
    {
        return $"Date: {GetDate()}\n{_activityType} ({GetTime()} min)- Number of Laps: {GetLaps()}, Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace()} min per mile";
    }
    public decimal GetLaps()
    {
        return _numOfLaps;
    }
}