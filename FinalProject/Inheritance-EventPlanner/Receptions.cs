public class Reception:Event
{
    private string _companyEmail;
    public Reception(int capacity, bool haslimit, string eventTitle, string description, string date, int time, Address address, string coEmail) : base(capacity, haslimit, eventTitle, description, date, time, address)
    {
        _companyEmail = coEmail;
    }
        public string FullDetails()
    {
        return $"Title: {GetEventTitle()}\nDescription: {GetDescription()}\nDate: {GetDate()}\nTime: {GetTime()}\nAddress: {GetAddress().AllInfo()}\nEmail: {_companyEmail}";
    }
        public string ShortDescription()
    {
        return $"Description: {GetDescription()}\nTitle: {GetEventTitle()}\nDate: {GetDate()}\nTime: {GetTime()}";
    }
}