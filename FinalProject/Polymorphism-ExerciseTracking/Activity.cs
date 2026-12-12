public class Activity
{
    string _date;
    string _activityType;
    int _time;
    decimal _distance;
    decimal _speed;
    decimal _pace;

    public Activity(int min, decimal distance)
    {
        _date = DateOnly.FromDateTime(DateTime.Now).ToString();
        _activityType = "Activity";
        _time = min;
        _distance = distance;
        //_distance = distance/1000 * .62m;
        _pace = (_time/_distance);
        _speed = 60 / _pace;
    }
    
    public string GetDate()
    {
        return _date;
    }
    public virtual decimal GetDistance()
    {
        return _distance;
    }
    public virtual decimal GetTime()
    {
        return _time;
    }
        public virtual decimal GetSpeed()
    {
        return _speed;
    }
            public virtual decimal GetPace()
    {
        return _pace;
    }
    public virtual string GetSummary()
    {
        return $"Date: {_date}\n{_activityType} ({_time} min)- Distance {_distance} miles, Speed {_speed} mph, Pace: {_pace} min per mile";
    }
}