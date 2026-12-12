public class Event
{
    private int _capacity;    
    private bool _hasLimit;
    private string _eventTitle;
    private string _description;
    private string _date;
    private int _time;
    private Address _address;
    public Event(int capacity, bool hasLimit, string eventTitle, string description, string date, int time, Address address)
    {
        _capacity = capacity;    
        _hasLimit = hasLimit;
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }
    public Event(int capacity, string eventTitle, string description, string date, int time, Address address)
    {
        _capacity = capacity;    
        _hasLimit = true;
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }
    public string StandardDetails()
    {
        return $"Title: {_eventTitle}\nDescription: {_description}\nDate: {_date}\nTime: {_time}\nAddress: {_address.AllInfo()}";
    }
    
    public int GetCapacity()
    {
        return _capacity;
    }    
    public bool GetHasLimit()
    {
        return _hasLimit;
    }
    public string GetEventTitle()
    {
        return _eventTitle;
    }
    public string GetDescription()
    {
        return _description;
    }
    public string GetDate()
    {
        return _date;
    }
    public int GetTime()
    {
        return _time;
    }
    public Address GetAddress()
    {
        return _address;
    }
}