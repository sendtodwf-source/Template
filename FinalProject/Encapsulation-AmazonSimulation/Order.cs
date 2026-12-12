public class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;

    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }
    public string GetInvoice() // Returns a string with all the invoice info of the order being placed
    {
        string section = "\n";
        string pName = "";
        string pId = "";
        decimal price = 0;
        int quantity = 0;
        decimal shipping = 0;
        decimal gTotal = 0;

        if (_customer.GetAddress().IsInUSA())
        {
            shipping = 5;
        }
        else
        {
            shipping = 35;
        }
        foreach (Product pro in _products)
        {
            pName = pro.GetName();
            pId = pro.GetPId();
            price = pro.GetUnitPrice();
            quantity = pro.GetQuantity();
            section += $"Product :{pName} - ID: {pId} - UNIT PRICE: {price} - QUANTITY: {quantity}\n";
            gTotal += pro.GetCost();
        }
        string orderPrint = "";
        gTotal = shipping + gTotal;
        orderPrint = $"Shipping: ${shipping}\nGrand Total ${gTotal}";
        return orderPrint;
    }

    public string GetShipping() // Returns a string with all the shipping info of the order being placed
    {
        string shipping = $"Customer: {_customer.GetName()}\nAddress: {_customer.GetAddress().AllInfo()}";
        return shipping;
    }

        public string GetPacking() // Returns a string of the packing info of the order being placed
    {
        string section = "";
        string pName = "";
        string pId = "";

        foreach (Product pro in _products)
        {
            pName = pro.GetName();
            pId = pro.GetPId();
            section += $"{pName}, {pId}\n";
        }
        string packing = "";
        packing = $"\n{section}";
        return packing;
    }

}