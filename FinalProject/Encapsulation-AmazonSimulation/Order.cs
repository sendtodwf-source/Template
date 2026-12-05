public class Order
{
    private List<Product> _products = new List<Product>();
    private string _customer;

    public Order(List<Product> products, string customer)
    {
        _products = products;
        _customer = customer;
    }

}