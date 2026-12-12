public class Cycling:Activity
{
    string _activityType;

    public Cycling(int min, decimal distance):base(min, distance)
    {
        _activityType = "Cycling";
        
    }
}