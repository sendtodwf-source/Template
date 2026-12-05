public class Customer
{

    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public bool IsInUSA()
    {
        string country =_address.GetCountry();
        bool close = false;

        if (country.ToLower() == "usa")
        {
            close = true;
        }
        else
        {
            close = false;
        }
        return close;
    }
}