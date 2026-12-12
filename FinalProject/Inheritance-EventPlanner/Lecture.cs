public class Lecture:Event
{
    private string _speaker;
    public Lecture(int capacity, bool haslimit, string eventTitle, string description, string date, int time, Address address, string speaker) : base(capacity, haslimit, eventTitle, description, date, time, address)
    {
        _speaker = speaker;
    }
        public string FullDetails()
    {
        return $"Title: {GetEventTitle()}\nDescription: {GetDescription()}\nSpeaker: {_speaker}\nCapacity: {GetCapacity()}\nDate: {GetDate()}\nTime: {GetTime()}\nAddress: {GetAddress().AllInfo()}";
    }
        public string ShortDescription()
    {
        return $"Description: {GetDescription()}\nTitle: {GetEventTitle()}\nDate: {GetDate()}\nTime: {GetTime()}";
    }
}