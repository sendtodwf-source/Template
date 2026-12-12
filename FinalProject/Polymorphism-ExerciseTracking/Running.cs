public class Running:Activity
{
    string _activityType;

    public Running(int min, decimal distance):base(min, distance)
    {
        _activityType = "Running";
        
    }
}