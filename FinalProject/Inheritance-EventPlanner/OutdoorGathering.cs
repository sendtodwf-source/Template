public class OutdoorGathering:Event
{
    private string _weatherForcast;
    public OutdoorGathering (int capacity, string eventTitle, string description, string date, int time, Address address, string weather) : base(capacity, eventTitle, description, date, time, address)
    {
        _weatherForcast = weather;
    }
        public string FullDetails()
    {
        return $"Title: {GetEventTitle()}\nDescription: {GetDescription()}\nDate: {GetTime()}\nAddress: {GetAddress().AllInfo()}\nWeather Forcast: {_weatherForcast}";
    }
        public string ShortDescription()
    {
        return $"Description: {GetDescription()}\nTitle: {GetEventTitle()}\nDate: {GetTime()}";
    }
}