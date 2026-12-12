public class Customer
{

    private string _name;
    private Address _address;

    public Customer(string name, Address address) // Constructor
    {
        _name = name;
        _address = address;
    }
    public string GetName() // Returns the name of the customer
    {
        return _name;
    }
    public Address GetAddress() // Returns an object of the address of the customer
    {
        return _address;
    }
}