using System;

class Program
{
    static void Main(string[] args)
    {
        List<Product> products1 = new List<Product>();

        Product pr11= new Product("Fruit Juice", "pId5465451", 10.89m , 4);
        Product pr12= new Product("Tooth paste", "pIdsdf545", 11.22m , 5);
        Product pr13= new Product("Cheese Cake", "pId5548451", 1.99m , 7);

        Address a1 = new Address("236", "Anyroad", "CityTown", "Wyoming", "USA");
        Customer c1 = new Customer("John", a1);
        products1.Add(pr11);
        products1.Add(pr12);
        products1.Add(pr13);

        Order ord1 = new Order(products1, c1);
        Console.WriteLine(ord1.GetShipping());
        Console.WriteLine(ord1.GetPacking());
        Console.WriteLine(ord1.GetInvoice());
        

    }
}