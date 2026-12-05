public class Product
{
    private string _pName;
    private string _pId;
    private decimal _price;
    private int _quantity;

    public Product(string name, string pId, decimal price, int quantity)
    {
        _pName = name;
        _pId = pId;
        _price = price;
        _quantity = quantity;
    }

    public void SetPName(string name)
    {
        _pName = name;
    }
    public void SetPId(string pId)
    {
        _pId = pId;
    }
    public void SetPrice(decimal price)
    {
        _price = price;
    }

    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }

    public decimal GetCost()
    {
        return _price * _quantity;
    }
}